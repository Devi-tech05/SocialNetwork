using SocialNetwork.Messaging.Api.Integration.RabbitMq.Contracts;
using SocialNetwork.Messaging.Services.Abstractions.Services;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class FriendshipEventHandler : IIntegrationMessageHandler
{
    private readonly IFriendshipReplicaUpdater _replica;
    private readonly ILogger<FriendshipEventHandler> _logger;

    public FriendshipEventHandler(IFriendshipReplicaUpdater replica, ILogger<FriendshipEventHandler> logger)
    {
        _replica = replica;
        _logger = logger;
    }

    public async Task HandleAsync(IncomingMessage message, CancellationToken cancellationToken)
    {
        var isFriend = message.RoutingKey switch
        {
            MessagingTopology.SocialGraph.FriendshipAccepted => true,
            MessagingTopology.SocialGraph.FriendshipEnded => false,
            _ => throw new InvalidMessageException($"Routing key '{message.RoutingKey}' is not a friendship event.")
        };

        var change = IntegrationJson.Deserialize<FriendshipChangedEvent>(message);
        EnsureValid(change);

        var result = isFriend
            ? await _replica.ApplyFriendshipAcceptedAsync(change.UserAId, change.UserBId, change.Version, cancellationToken)
            : await _replica.ApplyFriendshipEndedAsync(change.UserAId, change.UserBId, change.Version, cancellationToken);

        _logger.LogInformation("Friendship event {RoutingKey} version {Version}: {Result}.",
            message.RoutingKey, change.Version, result);
    }

    private static void EnsureValid(FriendshipChangedEvent change)
    {
        if (change.UserAId == Guid.Empty || change.UserBId == Guid.Empty)
        {
            throw new InvalidMessageException("A friendship event needs two non-empty user ids.");
        }

        if (change.UserAId == change.UserBId)
        {
            throw new InvalidMessageException("A friendship event needs two different users.");
        }

        if (change.Version <= 0)
        {
            throw new InvalidMessageException("A friendship event needs a positive version.");
        }
    }
}
