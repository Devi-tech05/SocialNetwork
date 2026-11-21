using Microsoft.Extensions.Options;
using SocialNetwork.EventBus.Connection;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class FriendshipEventsConsumer : MessagingConsumer<FriendshipEventHandler>
{
    public FriendshipEventsConsumer(
        IRabbitMqConnectionProvider connections,
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqOptions> options,
        ILogger<FriendshipEventsConsumer> logger)
        : base(connections, scopeFactory, options, logger)
    {
    }

    protected override string QueueName => MessagingTopology.SocialGraph.FriendshipQueue;

    protected override string Exchange => MessagingTopology.SocialGraph.Exchange;

    protected override IReadOnlyCollection<string> RoutingKeys { get; } =
        [MessagingTopology.SocialGraph.FriendshipAccepted, MessagingTopology.SocialGraph.FriendshipEnded];
}
