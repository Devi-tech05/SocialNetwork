using Microsoft.Extensions.Options;
using SocialNetwork.EventBus.Abstractions;
using SocialNetwork.EventBus.Outbox;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Repositories.RabbitMq.Outbox;

// Feeds Messaging's existing OutboxMessage table to the shared OutboxPublisher.
public sealed class OutboxStore : IOutboxStore
{
    private readonly IUnitOfWork _uow;
    private readonly AuditRetentionQueue _auditRetention;
    private readonly TimeProvider _timeProvider;
    private readonly RabbitMqOptions _options;
    private readonly Dictionary<Guid, OutboxMessage> _loaded = new();

    public OutboxStore(
        IUnitOfWork uow,
        AuditRetentionQueue auditRetention,
        TimeProvider timeProvider,
        IOptions<RabbitMqOptions> options)
    {
        _uow = uow;
        _auditRetention = auditRetention;
        _timeProvider = timeProvider;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<OutboxEnvelope>> GetPendingAsync(int take, CancellationToken ct)
    {
        var messages = await _uow.OutboxMessages.GetPendingAsync(take, _options.OutboxMaxAttempts, ct);
        if (messages.Count == 0)
        {
            return [];
        }

        // Nothing is handed to the publisher until the retention queue is bound, so no audit event can be
        // published while it would still be unroutable. If RabbitMQ is down this throws and the events stay here.
        await _auditRetention.EnsureDeclaredAsync(ct);

        foreach (var message in messages)
        {
            _loaded[message.Id] = message;
        }

        return messages.Select(m => new OutboxEnvelope(m.Id, m.Type, m.Payload)).ToList();
    }

    public void MarkPublished(Guid id)
    {
        var message = _loaded[id];
        message.ProcessedAt = _timeProvider.GetUtcNow().UtcDateTime;
        message.LastError = null;
    }

    public void MarkFailed(Guid id, string error)
    {
        var message = _loaded[id];
        message.Attempts++;
        message.LastError = error.Length <= OutboxMessage.LastErrorMaxLength ? error : error[..OutboxMessage.LastErrorMaxLength];
    }

    public Task SaveChangesAsync(CancellationToken ct) => _uow.SaveChangesAsync(ct);
}
