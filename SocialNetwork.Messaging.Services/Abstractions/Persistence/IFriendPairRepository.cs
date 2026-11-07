using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Services.Abstractions.Persistence;

public interface IFriendPairRepository
{
    Task<bool> ExistsAsync(UserPair pair, CancellationToken cancellationToken = default);

    Task<FriendPairReplica?> GetAsync(UserPair pair, CancellationToken cancellationToken = default);

    void Add(FriendPairReplica pair);

    void Remove(FriendPairReplica pair);
}
