using System.Collections.Concurrent;
using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;
using SocialNetwork.EventBus.Abstractions;
using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Auth.Contracts.SessionValidation;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Repositories.RabbitMq.SessionValidation;

public sealed class RabbitMqAccessTokenValidator : IAccessTokenValidator, IAsyncDisposable
{
    private readonly IRabbitMqConnectionProvider _connections;
    private readonly RabbitMqOptions _options;
    private readonly ILogger<RabbitMqAccessTokenValidator> _logger;
    private readonly ConcurrentDictionary<string, TaskCompletionSource<SessionValidationReply>> _pendingReplies = new();
    private readonly SemaphoreSlim _channelGate = new(1, 1);
    private readonly SemaphoreSlim _publishGate = new(1, 1);
    private IChannel? _channel;

    public RabbitMqAccessTokenValidator(
        IRabbitMqConnectionProvider connections,
        IOptions<RabbitMqOptions> options,
        ILogger<RabbitMqAccessTokenValidator> logger)
    {
        _connections = connections;
        _options = options.Value;
        _logger = logger;
        ReplyQueue = $"messaging.session-replies.{Guid.NewGuid():N}";
    }

    public string ReplyQueue { get; }

    public static AuthenticatedUser? ToAuthenticatedUser(SessionValidationReply reply)
    {
        switch (reply.Status)
        {
            case SessionValidationStatus.Valid:
            case SessionValidationStatus.MustChangePassword:
                if (reply.UserId is not { } userId || userId == Guid.Empty)
                {
                    throw new DependencyUnavailableException("The Auth service confirmed a session without a user id.");
                }

                var isSuperAdmin = reply.Roles?.Contains(AuthenticatedUser.SuperAdminRole, StringComparer.Ordinal) == true;
                return new AuthenticatedUser(userId, isSuperAdmin, reply.Status == SessionValidationStatus.MustChangePassword);

            case SessionValidationStatus.Invalid:
                return null;

            case SessionValidationStatus.Unavailable:
                throw new DependencyUnavailableException("The Auth service could not validate the session.");

            default:
                throw new DependencyUnavailableException("The Auth service sent an unknown session validation status.");
        }
    }

    public async Task<AuthenticatedUser?> ValidateAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_options.SessionValidationTimeout);

        var correlationId = Guid.NewGuid().ToString("N");
        var pendingReply = new TaskCompletionSource<SessionValidationReply>(TaskCreationOptions.RunContinuationsAsynchronously);
        _pendingReplies[correlationId] = pendingReply;

        try
        {
            await SendRequestAsync(accessToken, correlationId, timeout.Token);

            var reply = await pendingReply.Task.WaitAsync(timeout.Token);
            return ToAuthenticatedUser(reply);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new DependencyUnavailableException("The Auth service did not answer the session validation request in time.");
        }
        finally
        {
            _pendingReplies.TryRemove(correlationId, out _);
        }
    }

    public async ValueTask DisposeAsync()
    {
        var channel = _channel;
        _channel = null;

        if (channel is not null)
        {
            await DisposeQuietlyAsync(channel);
        }

        FailPendingReplies();
    }

    private async Task DisposeQuietlyAsync(IChannel channel)
    {
        try
        {
            await channel.DisposeAsync();
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "The session validation channel could not be disposed cleanly.");
        }
    }

    private async Task SendRequestAsync(string accessToken, string correlationId, CancellationToken cancellationToken)
    {
        try
        {
            var channel = await GetChannelAsync(cancellationToken);

            var properties = new BasicProperties
            {
                MessageId = correlationId,
                CorrelationId = correlationId,
                ReplyTo = ReplyQueue,
                Type = MessagingTopology.Auth.SessionValidationRequestType,
                ContentType = "application/json",
                AppId = _options.ClientName,
                DeliveryMode = DeliveryModes.Transient,
                Expiration = ((long)_options.SessionValidationTimeout.TotalMilliseconds).ToString(CultureInfo.InvariantCulture),
                Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds())
            };

            var body = JsonSerializer.SerializeToUtf8Bytes(new SessionValidationRequest(accessToken), IntegrationJson.Options);

            await _publishGate.WaitAsync(cancellationToken);
            try
            {
                await channel.BasicPublishAsync(
                    exchange: string.Empty,
                    routingKey: MessagingTopology.Auth.SessionValidationQueue,
                    mandatory: true,
                    basicProperties: properties,
                    body: body,
                    cancellationToken: cancellationToken);
            }
            finally
            {
                _publishGate.Release();
            }
        }
        catch (PublishReturnException)
        {
            throw new DependencyUnavailableException(
                $"No Auth consumer is listening on queue '{MessagingTopology.Auth.SessionValidationQueue}'.");
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "The session validation request could not be sent through RabbitMQ.");
            throw new DependencyUnavailableException("RabbitMQ is not reachable, so the session cannot be validated.");
        }
    }

    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        var current = _channel;
        if (current is { IsOpen: true })
        {
            return current;
        }

        await _channelGate.WaitAsync(cancellationToken);
        try
        {
            if (_channel is { IsOpen: true })
            {
                return _channel;
            }

            if (_channel is not null)
            {
                await DisposeQuietlyAsync(_channel);
                _channel = null;
            }

            var connection = await _connections.GetConnectionAsync(cancellationToken);
            var channel = await connection.CreateChannelAsync(
                new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
                cancellationToken);

            try
            {
                channel.ChannelShutdownAsync += (_, _) =>
                {
                    FailPendingReplies();
                    return Task.CompletedTask;
                };

                await channel.QueueDeclareAsync(
                    ReplyQueue, durable: false, exclusive: true, autoDelete: true, cancellationToken: cancellationToken);

                var consumer = new AsyncEventingBasicConsumer(channel);
                consumer.ReceivedAsync += (_, delivery) =>
                {
                    CompletePendingReply(delivery);
                    return Task.CompletedTask;
                };

                await channel.BasicConsumeAsync(ReplyQueue, autoAck: true, consumer, cancellationToken);
            }
            catch
            {
                await channel.DisposeAsync();
                throw;
            }

            _channel = channel;
            return channel;
        }
        finally
        {
            _channelGate.Release();
        }
    }

    private void CompletePendingReply(BasicDeliverEventArgs delivery)
    {
        var correlationId = delivery.BasicProperties.CorrelationId;

        if (correlationId is null || !_pendingReplies.TryRemove(correlationId, out var pendingReply))
        {
            _logger.LogDebug("Ignoring a session validation reply that has no waiting request.");
            return;
        }

        try
        {
            var reply = JsonSerializer.Deserialize<SessionValidationReply>(delivery.Body.Span, IntegrationJson.Options)
                ?? throw new JsonException("The reply body is empty.");

            pendingReply.TrySetResult(reply);
        }
        catch (JsonException)
        {
            pendingReply.TrySetException(
                new DependencyUnavailableException("The Auth service sent a malformed session validation reply."));
        }
    }

    private void FailPendingReplies()
    {
        foreach (var correlationId in _pendingReplies.Keys)
        {
            if (_pendingReplies.TryRemove(correlationId, out var pendingReply))
            {
                pendingReply.TrySetException(
                    new DependencyUnavailableException("The RabbitMQ channel closed before the Auth service answered."));
            }
        }
    }
}
