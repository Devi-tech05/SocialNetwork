using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Services.Abstractions.Persistence;

public interface IFriendPairRepository
{
    // True only while the stored friendship state says the pair is currently friends (IsFriend). A row with
    // IsFriend = false remains after an unfriend so older events can be ignored by version.
    Task<bool> AreFriendsAsync(UserPair pair, CancellationToken cancellationToken = default);

    Task<bool> HasStateAsync(UserPair pair, CancellationToken cancellationToken = default);

    Task<bool> TryAdvanceAsync(UserPair pair, bool isFriend, long version, CancellationToken cancellationToken = default);

    void Add(FriendshipState pair);
}
