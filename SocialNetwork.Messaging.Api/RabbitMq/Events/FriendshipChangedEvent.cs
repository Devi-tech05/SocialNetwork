namespace SocialNetwork.Messaging.Api.RabbitMq.Events;

public sealed record FriendshipChangedEvent(Guid UserAId, Guid UserBId, long Version, DateTime OccurredAt);
