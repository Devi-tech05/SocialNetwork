namespace SocialNetwork.Messaging.Services.Abstractions.Services;

public interface IFriendshipReplicaUpdater
{
    Task<ReplicaUpdateResult> ApplyFriendshipAcceptedAsync(Guid firstUserId, Guid secondUserId, long version, CancellationToken ct);

    Task<ReplicaUpdateResult> ApplyFriendshipEndedAsync(Guid firstUserId, Guid secondUserId, long version, CancellationToken ct);
}
