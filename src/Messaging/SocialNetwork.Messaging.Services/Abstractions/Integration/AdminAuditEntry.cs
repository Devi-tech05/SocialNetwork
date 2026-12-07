namespace SocialNetwork.Messaging.Services.Abstractions.Integration;

public sealed record AdminAuditEntry(
    Guid AdminId,
    string Action,
    string EntityType,
    string EntityId,
    string? Reason,
    DateTime OccurredAt);
