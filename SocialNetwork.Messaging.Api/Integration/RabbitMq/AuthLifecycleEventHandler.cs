using SocialNetwork.Messaging.Api.Integration.RabbitMq.Contracts;
using SocialNetwork.Messaging.Services.Abstractions.Services;

namespace SocialNetwork.Messaging.Api.Integration.RabbitMq;

public sealed class AuthLifecycleEventHandler : IIntegrationMessageHandler
{
    private readonly IUserStatusReplicaUpdater _replica;
    private readonly ILogger<AuthLifecycleEventHandler> _logger;

    public AuthLifecycleEventHandler(IUserStatusReplicaUpdater replica, ILogger<AuthLifecycleEventHandler> logger)
    {
        _replica = replica;
        _logger = logger;
    }

    public async Task HandleAsync(IncomingMessage message, CancellationToken cancellationToken)
    {
        var (userId, isActive, changedAt) = message.RoutingKey switch
        {
            MessagingTopology.Auth.UserRegistered => FromRegistered(IntegrationJson.Deserialize<UserRegisteredEvent>(message)),
            MessagingTopology.Auth.UserDeactivated => FromDeactivated(IntegrationJson.Deserialize<UserDeactivatedEvent>(message)),
            MessagingTopology.Auth.UserActivated => FromActivated(IntegrationJson.Deserialize<UserActivatedEvent>(message)),
            _ => throw new InvalidMessageException($"Routing key '{message.RoutingKey}' is not a user status event.")
        };

        if (userId == Guid.Empty)
        {
            throw new InvalidMessageException("A user status event needs a non-empty user id.");
        }

        if (changedAt == default)
        {
            throw new InvalidMessageException("A user status event needs the time the change happened.");
        }

        var result = await _replica.ApplyUserStatusAsync(userId, isActive, changedAt, cancellationToken);

        _logger.LogInformation("User status event {RoutingKey}: {Result}.", message.RoutingKey, result);
    }

    private static (Guid UserId, bool IsActive, DateTime ChangedAt) FromRegistered(UserRegisteredEvent e) =>
        (e.UserId, true, e.RegisteredAt);

    private static (Guid UserId, bool IsActive, DateTime ChangedAt) FromDeactivated(UserDeactivatedEvent e) =>
        (e.UserId, false, e.DeactivatedAt);

    private static (Guid UserId, bool IsActive, DateTime ChangedAt) FromActivated(UserActivatedEvent e) =>
        (e.UserId, true, e.ActivatedAt);
}
