using Microsoft.EntityFrameworkCore;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Repositories.Data;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Repositories;

public class FriendPairRepository : IFriendPairRepository
{
    private readonly MessagingDbContext _context;

    public FriendPairRepository(MessagingDbContext context)
    {
        _context = context;
    }

    public Task<bool> ExistsAsync(UserPair pair, CancellationToken cancellationToken = default)
    {
        var lowId = pair.LowId;
        var highId = pair.HighId;

        return _context.FriendPairReplicas.AnyAsync(
            f => f.UserLowId == lowId && f.UserHighId == highId && f.IsFriend, cancellationToken);
    }

    public Task<bool> HasStateAsync(UserPair pair, CancellationToken cancellationToken = default)
    {
        var lowId = pair.LowId;
        var highId = pair.HighId;

        return _context.FriendPairReplicas.AnyAsync(
            f => f.UserLowId == lowId && f.UserHighId == highId, cancellationToken);
    }

    public async Task<bool> TryAdvanceAsync(
        UserPair pair, bool isFriend, long version, CancellationToken cancellationToken = default)
    {
        var lowId = pair.LowId;
        var highId = pair.HighId;

        var updated = await _context.FriendPairReplicas
            .Where(f => f.UserLowId == lowId && f.UserHighId == highId && f.Version < version)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(f => f.IsFriend, isFriend)
                    .SetProperty(f => f.Version, version),
                cancellationToken);

        return updated > 0;
    }

    public void Add(FriendPairReplica pair)
    {
        _context.FriendPairReplicas.Add(pair);
    }
}
