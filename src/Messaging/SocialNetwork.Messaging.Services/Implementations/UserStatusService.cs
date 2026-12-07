using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;
using SocialNetwork.Messaging.Services.Abstractions.Services;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Services.Implementations;

internal sealed class UserStatusService : IUserStatusUpdater
{
    private readonly IUnitOfWork _uow;

    public UserStatusService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<StateUpdateResult> ApplyUserStatusAsync(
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
            return StateUpdateResult.Applied;
        }

        if (await _uow.UserStatuses.HasStatusAsync(userId, ct))
        {
            return StateUpdateResult.IgnoredAsStale;
        }

        _uow.UserStatuses.Add(new UserStatus
        {
            UserId = userId,
            IsActive = isActive,
            StatusChangedAt = changedAt
        });

        try
        {
            await _uow.SaveChangesAsync(ct);
            return StateUpdateResult.Applied;
        }
        catch (DuplicateKeyException)
        {
            _uow.DiscardPendingChanges();

            return await _uow.UserStatuses.TryAdvanceAsync(userId, isActive, changedAt, ct)
                ? StateUpdateResult.Applied
                : StateUpdateResult.IgnoredAsStale;
        }
    }
}
