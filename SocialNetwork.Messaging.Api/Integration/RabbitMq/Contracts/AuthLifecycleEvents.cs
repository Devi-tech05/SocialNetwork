namespace SocialNetwork.Messaging.Api.Integration.RabbitMq.Contracts;

public sealed record UserRegisteredEvent(Guid UserId, DateTime RegisteredAt);

public sealed record UserDeactivatedEvent(Guid UserId, DateTime DeactivatedAt);

public sealed record UserActivatedEvent(Guid UserId, DateTime ActivatedAt);
