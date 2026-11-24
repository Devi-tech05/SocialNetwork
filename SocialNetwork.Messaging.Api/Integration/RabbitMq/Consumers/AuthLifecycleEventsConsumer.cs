using Microsoft.Extensions.Options;
using SocialNetwork.EventBus.Connection;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class AuthLifecycleEventsConsumer : MessagingConsumer<AuthLifecycleEventHandler>
{
    public AuthLifecycleEventsConsumer(
        IRabbitMqConnectionProvider connections,
        IServiceScopeFactory scopeFactory,
        IOptions<RabbitMqOptions> options,
        ILogger<AuthLifecycleEventsConsumer> logger)
        : base(connections, scopeFactory, options, logger)
    {
    }

    protected override string QueueName => MessagingTopology.Auth.UserStatusQueue;

    protected override string Exchange => MessagingTopology.Auth.Exchange;

    protected override IReadOnlyCollection<string> RoutingKeys { get; } =
        [MessagingTopology.Auth.UserRegistered, MessagingTopology.Auth.UserDeactivated, MessagingTopology.Auth.UserActivated];
}
