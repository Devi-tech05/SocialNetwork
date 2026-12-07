namespace SocialNetwork.Auth.Contracts.Events.Lifecycle;

public sealed record UserDeactivatedEvent(Guid UserId, Guid ActorId, string? Reason, DateTime DeactivatedAt);
