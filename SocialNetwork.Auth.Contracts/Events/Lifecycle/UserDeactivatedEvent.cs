namespace SocialNetwork.Auth.Contracts.Events;

public sealed record UserDeactivatedEvent(Guid UserId, Guid ActorId, string? Reason, DateTime DeactivatedAt);
