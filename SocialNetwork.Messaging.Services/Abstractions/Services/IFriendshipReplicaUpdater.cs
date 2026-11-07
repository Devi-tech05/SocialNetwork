namespace SocialNetwork.Messaging.Services.Abstractions.Services;

public interface IFriendshipReplicaUpdater
{
    Task ApplyFriendshipAcceptedAsync(Guid firstUserId, Guid secondUserId, CancellationToken ct);

    Task ApplyFriendshipEndedAsync(Guid firstUserId, Guid secondUserId, CancellationToken ct);
}
