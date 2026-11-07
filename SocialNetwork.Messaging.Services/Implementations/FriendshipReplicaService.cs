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

    public async Task ApplyFriendshipAcceptedAsync(Guid firstUserId, Guid secondUserId, CancellationToken ct)
    {
        var pair = UserPair.Create(firstUserId, secondUserId);

        if (await _uow.FriendPairs.ExistsAsync(pair, ct))
        {
            return;
        }

        _uow.FriendPairs.Add(new FriendPairReplica { UserLowId = pair.LowId, UserHighId = pair.HighId });

        try
        {
            await _uow.SaveChangesAsync(ct);
        }
        catch (DuplicateKeyException)
        {
            _uow.DiscardPendingChanges();
        }
    }

    public async Task ApplyFriendshipEndedAsync(Guid firstUserId, Guid secondUserId, CancellationToken ct)
    {
        var pair = UserPair.Create(firstUserId, secondUserId);
        var existing = await _uow.FriendPairs.GetAsync(pair, ct);

        if (existing is null)
        {
            return;
        }

        _uow.FriendPairs.Remove(existing);

        try
        {
            await _uow.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            _uow.DiscardPendingChanges();
        }
    }
}
