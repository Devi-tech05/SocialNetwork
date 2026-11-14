using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;
using SocialNetwork.Messaging.Services.Abstractions.Services;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Services.Implementations;

internal sealed class UserStatusReplicaService : IUserStatusReplicaUpdater
{
    private readonly IUnitOfWork _uow;

    public UserStatusReplicaService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<ReplicaUpdateResult> ApplyUserStatusAsync(
        Guid userId, bool isActive, DateTime statusChangedAt, CancellationToken ct)
    {
        if (userId == Guid.Empty)
        {
            throw new ArgumentException("A user status change needs a non-empty user id.", nameof(userId));
        }

        if (statusChangedAt == default)
        {
            throw new ArgumentException("A user status change needs the time it happened.", nameof(statusChangedAt));
        }

        var changedAt = statusChangedAt.Kind == DateTimeKind.Local ? statusChangedAt.ToUniversalTime() : statusChangedAt;

        if (await _uow.UserStatuses.TryAdvanceAsync(userId, isActive, changedAt, ct))
        {
            return ReplicaUpdateResult.Applied;
        }

        if (await _uow.UserStatuses.HasStatusAsync(userId, ct))
        {
            return ReplicaUpdateResult.IgnoredAsStale;
        }

        _uow.UserStatuses.Add(new UserStatusReplica
        {
            UserId = userId,
            IsActive = isActive,
            StatusChangedAt = changedAt
        });

        try
        {
            await _uow.SaveChangesAsync(ct);
            return ReplicaUpdateResult.Applied;
        }
        catch (DuplicateKeyException)
        {
            _uow.DiscardPendingChanges();

            return await _uow.UserStatuses.TryAdvanceAsync(userId, isActive, changedAt, ct)
                ? ReplicaUpdateResult.Applied
                : ReplicaUpdateResult.IgnoredAsStale;
        }
    }
}
