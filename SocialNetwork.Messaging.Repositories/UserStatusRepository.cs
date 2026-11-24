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

        var activeIds = await _context.UserStatuses
            .AsNoTracking()
            .Where(u => ids.Contains(u.UserId) && u.IsActive)
            .Select(u => u.UserId)
            .ToListAsync(cancellationToken);

        return activeIds.ToHashSet();
    }

    public Task<bool> HasStatusAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return _context.UserStatuses.AnyAsync(u => u.UserId == userId, cancellationToken);
    }

    public async Task<bool> TryAdvanceAsync(
        Guid userId, bool isActive, DateTime statusChangedAt, CancellationToken cancellationToken = default)
    {
        var updated = await _context.UserStatuses
            .Where(u => u.UserId == userId && u.StatusChangedAt < statusChangedAt)
            .ExecuteUpdateAsync(
                setters => setters
                    .SetProperty(u => u.IsActive, isActive)
                    .SetProperty(u => u.StatusChangedAt, statusChangedAt),
                cancellationToken);

        return updated > 0;
    }

    public void Add(UserStatus status)
    {
        _context.UserStatuses.Add(status);
    }
}
