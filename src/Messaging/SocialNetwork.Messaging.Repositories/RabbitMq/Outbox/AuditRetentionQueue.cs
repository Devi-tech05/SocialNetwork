using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using SocialNetwork.EventBus.Abstractions;
using SocialNetwork.Messaging.Contracts.Events;

namespace SocialNetwork.Messaging.Repositories.RabbitMq.Outbox;

// The shared OutboxPublisher publishes with mandatory: false, so RabbitMQ silently drops an event that no
// queue is bound to. No service consumes Messaging's audit events yet, so this durable queue is bound to
// them and keeps every one until an audit consumer takes them over.
public sealed class AuditRetentionQueue
{
    private readonly IRabbitMqConnectionProvider _connections;
    private readonly ILogger<AuditRetentionQueue> _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private volatile bool _declared;

    public AuditRetentionQueue(IRabbitMqConnectionProvider connections, ILogger<AuditRetentionQueue> logger)
    {
        _connections = connections;
        _logger = logger;
    }

    public async Task EnsureDeclaredAsync(CancellationToken cancellationToken)
    {
        if (_declared)
        {
            return;
        }

        await _gate.WaitAsync(cancellationToken);
        try
        {
            if (_declared)
            {
                return;
            }

            var connection = await _connections.GetConnectionAsync(cancellationToken);
            await using var channel = await connection.CreateChannelAsync(cancellationToken: cancellationToken);

            await channel.ExchangeDeclareAsync(
                MessagingEvents.Exchange, ExchangeType.Topic, durable: true, autoDelete: false,
                cancellationToken: cancellationToken);

            await channel.QueueDeclareAsync(
                MessagingTopology.AuditRetentionQueue, durable: true, exclusive: false, autoDelete: false,
                cancellationToken: cancellationToken);

            await channel.QueueBindAsync(
                MessagingTopology.AuditRetentionQueue, MessagingEvents.Exchange, MessagingEvents.AdminActionAudited,
                cancellationToken: cancellationToken);

            _declared = true;
            _logger.LogInformation("Audit events on {Exchange} are retained in queue {Queue}.",
                MessagingEvents.Exchange, MessagingTopology.AuditRetentionQueue);
        }
        finally
        {
            _gate.Release();
        }
    }
}
