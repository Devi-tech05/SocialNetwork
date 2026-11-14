using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Services.Abstractions.Persistence;

public interface IFriendPairRepository
{
    Task<bool> ExistsAsync(UserPair pair, CancellationToken cancellationToken = default);

    Task<bool> HasStateAsync(UserPair pair, CancellationToken cancellationToken = default);

    Task<bool> TryAdvanceAsync(UserPair pair, bool isFriend, long version, CancellationToken cancellationToken = default);

    void Add(FriendPairReplica pair);
}
