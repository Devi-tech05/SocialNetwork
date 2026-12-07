using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;
using SocialNetwork.Messaging.Services.Abstractions.Services;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Services.Implementations;

internal sealed class FriendshipStateService : IFriendshipStateUpdater
{
    private readonly IUnitOfWork _uow;

    public FriendshipStateService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<StateUpdateResult> ApplyFriendshipAcceptedAsync(
        Guid firstUserId, Guid secondUserId, long version, CancellationToken ct)
    {
        return ApplyAsync(firstUserId, secondUserId, isFriend: true, version, ct);
    }

    public Task<StateUpdateResult> ApplyFriendshipEndedAsync(
        Guid firstUserId, Guid secondUserId, long version, CancellationToken ct)
    {
        return ApplyAsync(firstUserId, secondUserId, isFriend: false, version, ct);
    }

    private async Task<StateUpdateResult> ApplyAsync(
        Guid firstUserId, Guid secondUserId, bool isFriend, long version, CancellationToken ct)
    {
        if (firstUserId == Guid.Empty || secondUserId == Guid.Empty)
        {
            throw new ArgumentException("A friendship needs two non-empty user ids.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(version);

        var pair = UserPair.Create(firstUserId, secondUserId);

        if (await _uow.FriendPairs.TryAdvanceAsync(pair, isFriend, version, ct))
        {
            return StateUpdateResult.Applied;
        }

        if (await _uow.FriendPairs.HasStateAsync(pair, ct))
        {
            return StateUpdateResult.IgnoredAsStale;
        }

        _uow.FriendPairs.Add(new FriendshipState
        {
            UserLowId = pair.LowId,
            UserHighId = pair.HighId,
            IsFriend = isFriend,
            Version = version
        });

        try
        {
            await _uow.SaveChangesAsync(ct);
            return StateUpdateResult.Applied;
        }
        catch (DuplicateKeyException)
        {
            _uow.DiscardPendingChanges();

            return await _uow.FriendPairs.TryAdvanceAsync(pair, isFriend, version, ct)
                ? StateUpdateResult.Applied
                : StateUpdateResult.IgnoredAsStale;
        }
    }
}
