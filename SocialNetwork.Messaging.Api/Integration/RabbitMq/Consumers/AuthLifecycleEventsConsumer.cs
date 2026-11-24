using Microsoft.Extensions.Options;
using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Contracts.Events.Lifecycle;
using SocialNetwork.EventBus.Connection;
using SocialNetwork.EventBus.Consuming;
using SocialNetwork.Messaging.Services.Abstractions.Services;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq.Consumers;

public sealed class AuthLifecycleEventsConsumer(
    IRabbitMqConnectionProvider connections,
    IServiceScopeFactory scopeFactory,
    IOptions<RabbitMqOptions> options,
    ILogger<AuthLifecycleEventsConsumer> logger)
    : RabbitMqConsumer(connections, scopeFactory, logger)
{
    private readonly RabbitMqOptions _options = options.Value;
    private readonly ILogger<AuthLifecycleEventsConsumer> _logger = logger;

    protected override string QueueName => MessagingTopology.Auth.UserStatusQueue;
    protected override string Exchange => AuthEvents.Exchange;
    protected override IReadOnlyCollection<string> RoutingKeys =>
        [AuthEvents.RoutingKeys.UserRegistered,
        AuthEvents.RoutingKeys.UserDeactivated,
        AuthEvents.RoutingKeys.UserActivated];

    protected override ushort PrefetchCount => _options.PrefetchCount;
    protected override int MaxHandleAttempts => _options.MaxDeliveryAttempts;
    protected override TimeSpan HandleRetryDelay => _options.RetryDelay;

    protected override async Task HandleAsync(
        IServiceProvider services, Guid messageId, string routingKey,
        ReadOnlyMemory<byte> body, CancellationToken ct)
    {
        var updater = services.GetRequiredService<IUserStatusUpdater>();

        var (userId, isActive, changedAt) = routingKey switch
        {
            AuthEvents.RoutingKeys.UserRegistered => FromRegistered(Deserialize<UserRegisteredEvent>(body)),
            AuthEvents.RoutingKeys.UserDeactivated => FromDeactivated(Deserialize<UserDeactivatedEvent>(body)),
            AuthEvents.RoutingKeys.UserActivated => FromActivated(Deserialize<UserActivatedEvent>(body)),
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

    private static (Guid UserId, bool IsActive, DateTime ChangedAt) FromRegistered(UserRegisteredEvent e) =>
        (e.UserId, true, e.RegisteredAt);

    private static (Guid UserId, bool IsActive, DateTime ChangedAt) FromDeactivated(UserDeactivatedEvent e) =>
        (e.UserId, false, e.DeactivatedAt);

    private static (Guid UserId, bool IsActive, DateTime ChangedAt) FromActivated(UserActivatedEvent e) =>
        (e.UserId, true, e.ActivatedAt);
}
