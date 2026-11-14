using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;
using SocialNetwork.Messaging.Services.Abstractions.Services;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Services.Implementations;

internal sealed class FriendshipReplicaService : IFriendshipReplicaUpdater
{
    private readonly IUnitOfWork _uow;

    public FriendshipReplicaService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<ReplicaUpdateResult> ApplyFriendshipAcceptedAsync(
        Guid firstUserId, Guid secondUserId, long version, CancellationToken ct)
    {
        return ApplyAsync(firstUserId, secondUserId, isFriend: true, version, ct);
    }

    public Task<ReplicaUpdateResult> ApplyFriendshipEndedAsync(
        Guid firstUserId, Guid secondUserId, long version, CancellationToken ct)
    {
        return ApplyAsync(firstUserId, secondUserId, isFriend: false, version, ct);
    }

    private async Task<ReplicaUpdateResult> ApplyAsync(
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
            return ReplicaUpdateResult.Applied;
        }

        if (await _uow.FriendPairs.HasStateAsync(pair, ct))
        {
            return ReplicaUpdateResult.IgnoredAsStale;
        }

        _uow.FriendPairs.Add(new FriendPairReplica
        {
            UserLowId = pair.LowId,
            UserHighId = pair.HighId,
            IsFriend = isFriend,
            Version = version
        });

        try
        {
            await _uow.SaveChangesAsync(ct);
            return ReplicaUpdateResult.Applied;
        }
        catch (DuplicateKeyException)
        {
            _uow.DiscardPendingChanges();

            return await _uow.FriendPairs.TryAdvanceAsync(pair, isFriend, version, ct)
                ? ReplicaUpdateResult.Applied
                : ReplicaUpdateResult.IgnoredAsStale;
        }
    }
}
