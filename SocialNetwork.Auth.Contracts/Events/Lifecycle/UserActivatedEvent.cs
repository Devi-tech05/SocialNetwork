namespace SocialNetwork.Auth.Contracts.Events.Lifecycle;

public sealed record UserActivatedEvent(Guid UserId, Guid ActorId, DateTime ActivatedAt);
