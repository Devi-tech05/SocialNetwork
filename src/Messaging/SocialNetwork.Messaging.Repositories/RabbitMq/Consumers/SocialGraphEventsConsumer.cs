using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SocialNetwork.EventBus;
using SocialNetwork.EventBus.Abstractions;
using SocialNetwork.EventBus.Exceptions;
using SocialNetwork.Messaging.Repositories.RabbitMq.Events;
using SocialNetwork.Messaging.Services.Abstractions.Services;

namespace SocialNetwork.Messaging.Repositories.RabbitMq.Consumers;

public sealed class SocialGraphEventsConsumer(
    IRabbitMqConnectionProvider connections,
    IServiceScopeFactory scopeFactory,
    ILogger<SocialGraphEventsConsumer> logger)
    : RabbitMqConsumer(connections, scopeFactory, logger)
{
    private readonly ILogger<SocialGraphEventsConsumer> _logger = logger;

    protected override string QueueName => MessagingTopology.SocialGraph.FriendshipQueue;
    protected override string Exchange => MessagingTopology.SocialGraph.Exchange;
    protected override IReadOnlyCollection<string> RoutingKeys =>
        [MessagingTopology.SocialGraph.FriendshipAccepted,
        MessagingTopology.SocialGraph.FriendshipEnded];

    protected override async Task HandleAsync(
        IServiceProvider services, Guid messageId, string routingKey,
        ReadOnlyMemory<byte> body, CancellationToken ct)
    {
        var updater = services.GetRequiredService<IFriendshipStateUpdater>();

        var isFriend = routingKey switch
        {
            MessagingTopology.SocialGraph.FriendshipAccepted => true,
            MessagingTopology.SocialGraph.FriendshipEnded => false,
            _ => throw new InvalidMessageException($"Routing key '{routingKey}' is not a friendship event.")
        };

        var change = Deserialize<FriendshipChangedEvent>(body);
        EnsureValid(change);

        var result = isFriend
            ? await updater.ApplyFriendshipAcceptedAsync(change.UserAId, change.UserBId, change.Version, ct)
            : await updater.ApplyFriendshipEndedAsync(change.UserAId, change.UserBId, change.Version, ct);

        _logger.LogInformation("Friendship event {RoutingKey} version {Version}: {Result}.",
            routingKey, change.Version, result);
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
