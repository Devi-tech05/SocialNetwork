using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Contracts.Events.Lifecycle;
using SocialNetwork.EventBus;
using SocialNetwork.EventBus.Abstractions;
using SocialNetwork.EventBus.Exceptions;
using SocialNetwork.Profile.Application.Abstractions.Services;

namespace SocialNetwork.Profile.Infrastructure.RabbitMq;

public sealed class AuthEventsConsumer(
    IRabbitMqConnectionProvider connections,
    IServiceScopeFactory scopeFactory,
    ILogger<AuthEventsConsumer> logger)
    : RabbitMqConsumer(connections, scopeFactory, logger)
{
    protected override string QueueName => "profile.auth-events";
    protected override string Exchange => AuthEvents.Exchange;
    protected override IReadOnlyCollection<string> RoutingKeys =>
        [AuthEvents.RoutingKeys.UserRegistered,
        AuthEvents.RoutingKeys.UserDeactivated,
        AuthEvents.RoutingKeys.UserActivated];

    protected override Task HandleAsync(
        IServiceProvider services, Guid messageId, string routingKey,
        ReadOnlyMemory<byte> body, CancellationToken ct)
    {
        var handler = services.GetRequiredService<IUserEventsService>();

        return routingKey switch
        {
            AuthEvents.RoutingKeys.UserRegistered => handler.HandleUserRegisteredAsync(messageId, Deserialize<UserRegisteredEvent>(body), ct),
            AuthEvents.RoutingKeys.UserDeactivated => handler.HandleUserDeactivatedAsync(messageId, Deserialize<UserDeactivatedEvent>(body), ct),
            AuthEvents.RoutingKeys.UserActivated => handler.HandleUserActivatedAsync(messageId, Deserialize<UserActivatedEvent>(body), ct),
            _ => throw new InvalidMessageException($"Unknown routing key '{routingKey}'.")
        };
    }
}
