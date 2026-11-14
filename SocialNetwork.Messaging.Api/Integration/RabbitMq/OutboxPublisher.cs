using System.Text;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;
using SocialNetwork.Messaging.Contracts.Events;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class OutboxPublisher : BackgroundService
{
    private readonly RabbitMqConnectionProvider _connections;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly TimeProvider _timeProvider;
    private readonly RabbitMqOptions _options;
    private readonly ILogger<OutboxPublisher> _logger;
    private IChannel? _channel;

    public OutboxPublisher(
        RabbitMqConnectionProvider connections,
        IServiceScopeFactory scopeFactory,
        TimeProvider timeProvider,
        IOptions<RabbitMqOptions> options,
        ILogger<OutboxPublisher> logger)
    {
        _connections = connections;
        _scopeFactory = scopeFactory;
        _timeProvider = timeProvider;
        _options = options.Value;
        _logger = logger;
    }

    public enum BatchOutcome
    {
        Idle,
        Published,
        Blocked
    }

    public async Task<BatchOutcome> PublishPendingAsync(CancellationToken cancellationToken)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

        var pending = await uow.OutboxMessages.GetPendingAsync(_options.OutboxBatchSize, _options.OutboxMaxAttempts, cancellationToken);
        if (pending.Count == 0)
        {
            return BatchOutcome.Idle;
        }

        var outcome = BatchOutcome.Published;
        var channel = await GetChannelAsync(cancellationToken);

        foreach (var message in pending)
        {
            try
            {
                await channel.BasicPublishAsync(
                    MessagingEvents.Exchange,
                    message.Type,
                    mandatory: true,
                    CreateProperties(message),
                    Encoding.UTF8.GetBytes(message.Payload),
                    cancellationToken);

                message.ProcessedAt = _timeProvider.GetUtcNow().UtcDateTime;
                message.LastError = null;
            }
            catch (PublishReturnException)
            {
                message.LastError = $"No queue is bound to '{message.Type}' on '{MessagingEvents.Exchange}' yet.";
                _logger.LogWarning("Outbox event {MessageId} ({Type}) has no consumer queue yet; it stays in the outbox.",
                    message.Id, message.Type);
                outcome = BatchOutcome.Blocked;
                break;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                message.Attempts++;
                message.LastError = Truncate(ex.Message);
                _logger.LogWarning(ex, "Publishing outbox event {MessageId} failed on attempt {Attempts}.",
                    message.Id, message.Attempts);

                if (!channel.IsOpen)
                {
                    outcome = BatchOutcome.Blocked;
                    break;
                }
            }
        }

        await uow.SaveChangesAsync(CancellationToken.None);
        return outcome;
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        await base.StopAsync(cancellationToken);
        await ResetChannelAsync();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();

        while (!stoppingToken.IsCancellationRequested)
        {
            var delay = _options.OutboxPollInterval;

            try
            {
                if (await PublishPendingAsync(stoppingToken) == BatchOutcome.Blocked)
                {
                    delay = _options.RetryDelay;
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "The outbox could not be published; retrying in {Delay}.", _options.ReconnectDelay);
                await ResetChannelAsync();
                delay = _options.ReconnectDelay;
            }

            try
            {
                await Task.Delay(delay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task<IChannel> GetChannelAsync(CancellationToken cancellationToken)
    {
        if (_channel is { IsOpen: true })
        {
            return _channel;
        }

        await ResetChannelAsync();

        var connection = await _connections.GetConnectionAsync(cancellationToken);
        var channel = await connection.CreateChannelAsync(
            new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
            cancellationToken);

        try
        {
            await channel.ExchangeDeclareAsync(
                MessagingEvents.Exchange, ExchangeType.Topic, durable: true, autoDelete: false,
                cancellationToken: cancellationToken);
        }
        catch
        {
            await channel.DisposeAsync();
            throw;
        }

        _channel = channel;
        return channel;
    }

    private async Task ResetChannelAsync()
    {
        var channel = _channel;
        _channel = null;

        if (channel is null)
        {
            return;
        }

        try
        {
            await channel.DisposeAsync();
        }
        catch (Exception ex)
        {
            _logger.LogDebug(ex, "The outbox RabbitMQ channel could not be disposed cleanly.");
        }
    }

    private BasicProperties CreateProperties(OutboxMessage message)
    {
        return new BasicProperties
        {
            MessageId = message.Id.ToString(),
            CorrelationId = message.CorrelationId ?? message.Id.ToString(),
            Type = message.Type,
            ContentType = "application/json",
            AppId = _options.ClientName,
            DeliveryMode = DeliveryModes.Persistent,
            Timestamp = new AmqpTimestamp(new DateTimeOffset(DateTime.SpecifyKind(message.OccurredAt, DateTimeKind.Utc)).ToUnixTimeSeconds())
        };
    }

    private static string Truncate(string text)
    {
        return text.Length <= OutboxMessage.LastErrorMaxLength ? text : text[..OutboxMessage.LastErrorMaxLength];
    }
}
