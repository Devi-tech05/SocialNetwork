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
            f => f.UserLowId == lowId && f.UserHighId == highId, cancellationToken);
    }

    public Task<FriendPairReplica?> GetAsync(UserPair pair, CancellationToken cancellationToken = default)
    {
        var lowId = pair.LowId;
        var highId = pair.HighId;

        return _context.FriendPairReplicas.FirstOrDefaultAsync(
            f => f.UserLowId == lowId && f.UserHighId == highId, cancellationToken);
    }

    public void Add(FriendPairReplica pair)
    {
        _context.FriendPairReplicas.Add(pair);
    }

    public void Remove(FriendPairReplica pair)
    {
        _context.FriendPairReplicas.Remove(pair);
    }
}
