using Microsoft.Extensions.Options;
using SocialNetwork.EventBus.Connection;
using SocialNetwork.EventBus.Consuming;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

// Runs a Messaging handler on the shared consumer. The shared consumer dead-letters a message on its first
// failure, so a transient failure (for example the database being unavailable) is retried here first, each
// attempt in a fresh scope. A malformed message still goes straight to the dead-letter queue.
public abstract class MessagingConsumer<THandler> : RabbitMqConsumer
    where THandler : IIntegrationMessageHandler
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly RabbitMqOptions _options;
    private readonly ILogger _logger;

    protected MessagingConsumer(
        IRabbitMqConnectionProvider connections,
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqOptions> options,
        ILogger logger)
        : base(connections, scopeFactory, logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override ushort PrefetchCount => _options.PrefetchCount;

    protected override async Task HandleAsync(
        IServiceProvider services, Guid messageId, string routingKey, ReadOnlyMemory<byte> body, CancellationToken ct)
    {
        for (var attempt = 1; ; attempt++)
        {
            try
            {
                await using var scope = _scopeFactory.CreateAsyncScope();
                var handler = scope.ServiceProvider.GetRequiredService<THandler>();

                await handler.HandleAsync(new IncomingMessage(routingKey, messageId.ToString(), null, body, attempt), ct);
                return;
            }
            catch (Exception ex) when (ex is not InvalidMessageException
                && !ct.IsCancellationRequested
                && attempt < _options.MaxDeliveryAttempts)
            {
                _logger.LogWarning(ex, "Attempt {Attempt} of {MaxAttempts} for {RoutingKey} (MessageId: {MessageId}) failed; retrying in {Delay}.",
                    attempt, _options.MaxDeliveryAttempts, routingKey, messageId, _options.RetryDelay);
            }

            await Task.Delay(_options.RetryDelay, ct);
        }
    }
}
