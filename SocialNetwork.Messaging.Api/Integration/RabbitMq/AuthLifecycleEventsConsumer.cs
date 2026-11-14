using Microsoft.Extensions.Options;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class AuthLifecycleEventsConsumer : RabbitMqConsumerService<AuthLifecycleEventHandler>
{
    public static readonly ConsumerDefinition Topology = new(
        MessagingTopology.Auth.Exchange,
        MessagingTopology.Auth.UserStatusQueue,
        [MessagingTopology.Auth.UserRegistered, MessagingTopology.Auth.UserDeactivated, MessagingTopology.Auth.UserActivated]);

    public AuthLifecycleEventsConsumer(
        RabbitMqConnectionProvider connections,
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqOptions> options,
        ILogger<AuthLifecycleEventsConsumer> logger)
        : base(connections, scopeFactory, options, logger)
    {
    }

    protected override ConsumerDefinition Definition => Topology;
}
