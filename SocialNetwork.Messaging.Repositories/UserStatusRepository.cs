using Microsoft.EntityFrameworkCore;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Repositories.Data;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Repositories;

public class UserStatusRepository : IUserStatusRepository
{
    private readonly MessagingDbContext _context;

    public UserStatusRepository(MessagingDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlySet<Guid>> GetActiveUserIdsAsync(
        IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default)
    {
        var ids = userIds.Distinct().ToList();

        var activeIds = await _context.UserStatusReplicas
            .AsNoTracking()
            .Where(u => ids.Contains(u.UserId) && u.IsActive)
            .Select(u => u.UserId)
            .ToListAsync(cancellationToken);

        return activeIds.ToHashSet();
    }

    public Task<bool> HasStatusAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _context.UserStatusReplicas.AnyAsync(u => u.UserId == userId, cancellationToken);
    }

    public async Task<bool> TryAdvanceAsync(
        Guid userId, bool isActive, DateTime statusChangedAt, CancellationToken cancellationToken = default)
    {
        var updated = await _context.UserStatusReplicas
            .Where(u => u.UserId == userId && u.StatusChangedAt < statusChangedAt)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(u => u.IsActive, isActive)
                    .SetProperty(u => u.StatusChangedAt, statusChangedAt),
                cancellationToken);

        return updated > 0;
    }

    public void Add(UserStatusReplica status)
    {
        _context.UserStatusReplicas.Add(status);
    }
}
