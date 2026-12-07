namespace SocialNetwork.Messaging.Contracts.Events;

public sealed record AdminActionAuditedEvent(
    Guid EventId,
    string SourceService,
    Guid AdminId,
    string Action,
    string EntityType,
    string EntityId,
    string? Reason,
    DateTime OccurredAt);
