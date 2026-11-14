using System.Globalization;
using System.Text;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public abstract class RabbitMqConsumerService<THandler> : BackgroundService
    where THandler : IIntegrationMessageHandler
{
    public const string DeliveryAttemptHeader = "x-delivery-attempt";

    private readonly RabbitMqConnectionProvider _connections;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RabbitMqOptions _options;
    private readonly ILogger _logger;

    protected RabbitMqConsumerService(
        RabbitMqConnectionProvider connections,
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqOptions> options,
        ILogger logger)
    {
        _connections = connections;
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected abstract ConsumerDefinition Definition { get; }

    public static async Task DeclareTopologyAsync(
        IChannel channel, ConsumerDefinition definition, TimeSpan retryDelay, CancellationToken cancellationToken)
    {
        await channel.ExchangeDeclareAsync(
            definition.Exchange, ExchangeType.Topic, durable: true, autoDelete: false, cancellationToken: cancellationToken);

        await channel.ExchangeDeclareAsync(
            MessagingTopology.DeadLetterExchange, ExchangeType.Direct, durable: true, autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            definition.DeadLetterQueue, durable: true, exclusive: false, autoDelete: false,
            cancellationToken: cancellationToken);

        await channel.QueueBindAsync(
            definition.DeadLetterQueue, MessagingTopology.DeadLetterExchange, definition.DeadLetterQueue,
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            definition.Queue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-dead-letter-exchange"] = MessagingTopology.DeadLetterExchange,
                ["x-dead-letter-routing-key"] = definition.DeadLetterQueue
            },
            cancellationToken: cancellationToken);

        await channel.QueueDeclareAsync(
            definition.RetryQueue, durable: true, exclusive: false, autoDelete: false,
            arguments: new Dictionary<string, object?>
            {
                ["x-message-ttl"] = (int)retryDelay.TotalMilliseconds,
                ["x-dead-letter-exchange"] = string.Empty,
                ["x-dead-letter-routing-key"] = definition.Queue
            },
            cancellationToken: cancellationToken);

        foreach (var routingKey in definition.RoutingKeys)
        {
            await channel.QueueBindAsync(definition.Queue, definition.Exchange, routingKey, cancellationToken: cancellationToken);
        }
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ConsumeUntilChannelClosesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Consumer for {Queue} could not use RabbitMQ; reconnecting in {Delay}.",
                    Definition.Queue, _options.ReconnectDelay);
            }

            try
            {
                await Task.Delay(_options.ReconnectDelay, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task ConsumeUntilChannelClosesAsync(CancellationToken stoppingToken)
    {
        var connection = await _connections.GetConnectionAsync(stoppingToken);

        await using var channel = await connection.CreateChannelAsync(
            new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true),
            stoppingToken);

        var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        channel.ChannelShutdownAsync += (_, _) =>
        {
            closed.TrySetResult();
            return Task.CompletedTask;
        };

        await DeclareTopologyAsync(channel, Definition, _options.RetryDelay, stoppingToken);
        await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: _options.PrefetchCount, global: false, stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, delivery) => HandleDeliveryAsync(channel, delivery, stoppingToken);

        await channel.BasicConsumeAsync(Definition.Queue, autoAck: false, consumer, stoppingToken);
        _logger.LogInformation("Consuming RabbitMQ queue {Queue}.", Definition.Queue);

        await closed.Task.WaitAsync(stoppingToken);
        _logger.LogWarning("The RabbitMQ channel for {Queue} closed.", Definition.Queue);
    }

    private async Task HandleDeliveryAsync(IChannel channel, BasicDeliverEventArgs delivery, CancellationToken stoppingToken)
    {
        var properties = delivery.BasicProperties;
        var attempt = ReadDeliveryAttempt(properties.Headers);
        var message = new IncomingMessage(
            delivery.RoutingKey, properties.MessageId, properties.CorrelationId, delivery.Body.ToArray(), attempt);

        using var logScope = _logger.BeginScope(new Dictionary<string, object?>
        {
            ["Queue"] = Definition.Queue,
            ["RoutingKey"] = message.RoutingKey,
            ["MessageId"] = message.MessageId,
            ["CorrelationId"] = message.CorrelationId,
            ["DeliveryAttempt"] = attempt
        });

        Exception? failure = null;
        try
        {
            await using var scope = _scopeFactory.CreateAsyncScope();
            var handler = scope.ServiceProvider.GetRequiredService<THandler>();
            await handler.HandleAsync(message, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            return;
        }
        catch (Exception ex)
        {
            failure = ex;
        }

        try
        {
            if (failure is null)
            {
                await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, CancellationToken.None);
                return;
            }

            if (failure is InvalidMessageException || attempt >= _options.MaxDeliveryAttempts)
            {
                _logger.LogError(failure, "Dead-lettering the message after delivery attempt {Attempt}.", attempt);
                await channel.BasicNackAsync(delivery.DeliveryTag, multiple: false, requeue: false, CancellationToken.None);
                return;
            }

            _logger.LogWarning(failure, "Delivery attempt {Attempt} failed; retrying in {Delay}.", attempt, _options.RetryDelay);

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: Definition.RetryQueue,
                mandatory: true,
                basicProperties: CreateRetryProperties(properties, attempt + 1),
                body: message.Body,
                cancellationToken: CancellationToken.None);

            await channel.BasicAckAsync(delivery.DeliveryTag, multiple: false, CancellationToken.None);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "The message could not be settled; RabbitMQ will deliver it again.");
        }
    }

    private static BasicProperties CreateRetryProperties(IReadOnlyBasicProperties original, int nextAttempt)
    {
        var headers = original.Headers is null
            ? new Dictionary<string, object?>()
            : new Dictionary<string, object?>(original.Headers);

        headers[DeliveryAttemptHeader] = nextAttempt;

        return new BasicProperties
        {
            MessageId = original.MessageId,
            CorrelationId = original.CorrelationId,
            ContentType = original.ContentType,
            Type = original.Type,
            AppId = original.AppId,
            Timestamp = original.Timestamp,
            DeliveryMode = DeliveryModes.Persistent,
            Headers = headers
        };
    }

    private static int ReadDeliveryAttempt(IDictionary<string, object?>? headers)
    {
        if (headers is null || !headers.TryGetValue(DeliveryAttemptHeader, out var value))
        {
            return 1;
        }

        return value switch
        {
            int number when number > 0 => number,
            long number when number is > 0 and <= int.MaxValue => (int)number,
            byte[] text when int.TryParse(Encoding.UTF8.GetString(text), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) && number > 0 => number,
            _ => 1
        };
    }
}
