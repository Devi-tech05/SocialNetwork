using Microsoft.Extensions.Options;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class FriendshipEventsConsumer : RabbitMqConsumerService<FriendshipEventHandler>
{
    public static readonly ConsumerDefinition Topology = new(
        MessagingTopology.SocialGraph.Exchange,
        MessagingTopology.SocialGraph.FriendshipQueue,
        [MessagingTopology.SocialGraph.FriendshipAccepted, MessagingTopology.SocialGraph.FriendshipEnded]);

    public FriendshipEventsConsumer(
        RabbitMqConnectionProvider connections,
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqOptions> options,
        ILogger<FriendshipEventsConsumer> logger)
        : base(connections, scopeFactory, options, logger)
    {
    }

    protected override ConsumerDefinition Definition => Topology;
}
