namespace SocialNetwork.Messaging.Api.Integration.RabbitMq.Contracts;

public sealed record FriendshipChangedEvent(Guid UserAId, Guid UserBId, long Version, DateTime OccurredAt);
