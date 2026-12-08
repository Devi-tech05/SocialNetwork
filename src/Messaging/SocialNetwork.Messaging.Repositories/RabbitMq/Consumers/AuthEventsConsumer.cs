using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Contracts.Events.Lifecycle;
using SocialNetwork.EventBus;
using SocialNetwork.EventBus.Abstractions;
using SocialNetwork.EventBus.Exceptions;
using SocialNetwork.Messaging.Services.Abstractions.Services;

namespace SocialNetwork.Messaging.Repositories.RabbitMq.Consumers;

public sealed class AuthEventsConsumer(
    IRabbitMqConnectionProvider connections,
    IServiceScopeFactory scopeFactory,
    ILogger<AuthEventsConsumer> logger)
    : RabbitMqConsumer(connections, scopeFactory, logger)
{
    private readonly ILogger<AuthEventsConsumer> _logger = logger;

    protected override string QueueName => MessagingTopology.Auth.UserStatusQueue;
    protected override string Exchange => AuthEvents.Exchange;
    protected override IReadOnlyCollection<string> RoutingKeys =>
        [AuthEvents.RoutingKeys.UserRegistered,
        AuthEvents.RoutingKeys.UserDeactivated,
        AuthEvents.RoutingKeys.UserActivated];

    protected override async Task HandleAsync(
        IServiceProvider services, Guid messageId, string routingKey,
        ReadOnlyMemory<byte> body, CancellationToken ct)
    {
        var updater = services.GetRequiredService<IUserStatusUpdater>();

        var (userId, isActive, changedAt) = routingKey switch
        {
            AuthEvents.RoutingKeys.UserRegistered => Map(Deserialize<UserRegisteredEvent>(body)),
            AuthEvents.RoutingKeys.UserDeactivated => Map(Deserialize<UserDeactivatedEvent>(body)),
            AuthEvents.RoutingKeys.UserActivated => Map(Deserialize<UserActivatedEvent>(body)),
            _ => throw new InvalidMessageException($"Routing key '{routingKey}' is not a user status event.")
        };

        if (userId == Guid.Empty)
        {
            throw new InvalidMessageException("A user status event needs a non-empty user id.");
        }

        if (changedAt == default)
        {
            throw new InvalidMessageException("A user status event needs the time the change happened.");
        }

        var result = await updater.ApplyUserStatusAsync(userId, isActive, changedAt, ct);

        _logger.LogInformation("User status event {RoutingKey}: {Result}.", routingKey, result);
    }

    private static (Guid UserId, bool IsActive, DateTime ChangedAt) Map(object e) => e switch
    {
        UserRegisteredEvent r => (r.UserId, true, r.RegisteredAt),
        UserDeactivatedEvent d => (d.UserId, false, d.DeactivatedAt),
        UserActivatedEvent a => (a.UserId, true, a.ActivatedAt),
        _ => throw new InvalidMessageException($"Unsupported event {e.GetType().Name}.")
    };
}
