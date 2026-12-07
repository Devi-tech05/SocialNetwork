using System.Diagnostics;
using System.Text.Json;
using SocialNetwork.Messaging.Contracts.Events;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Services.Implementations;

internal sealed class OutboxAdminAuditSink : IAdminAuditSink
{
    private readonly IUnitOfWork _uow;

    public OutboxAdminAuditSink(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task RecordAsync(AdminAuditEntry entry, CancellationToken cancellationToken = default)
    {
        var eventId = Guid.NewGuid();

        var auditedEvent = new AdminActionAuditedEvent(
            eventId,
            MessagingEvents.SourceService,
            entry.AdminId,
            entry.Action,
            entry.EntityType,
            entry.EntityId,
            entry.Reason,
            entry.OccurredAt);

        _uow.OutboxMessages.Add(new OutboxMessage
        {
            Id = eventId,
            Type = MessagingEvents.AdminActionAudited,
            Payload = JsonSerializer.Serialize(auditedEvent),
            CorrelationId = Activity.Current?.TraceId.ToString(),
            OccurredAt = entry.OccurredAt
        });

        await _uow.SaveChangesAsync(cancellationToken);
    }
}
