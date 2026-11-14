namespace SocialNetwork.Messaging.Services.Abstractions.Services;

public interface IUserStatusReplicaUpdater
{
    Task<ReplicaUpdateResult> ApplyUserStatusAsync(Guid userId, bool isActive, DateTime statusChangedAt, CancellationToken ct);
}
