using Microsoft.EntityFrameworkCore;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Repositories.Data;
using SocialNetwork.Auth.Entities.Interfaces;

namespace SocialNetwork.Auth.Repositories.Implementations;

public class SessionRepository : BaseRepository<Session>, ISessionRepository
{
    public SessionRepository(AuthDbContext context) : base(context)
    {
    }

    public Task<Session?> GetByTokenHashWithUserAsync(byte[] tokenHash, CancellationToken cancellationToken = default)
    {
        return DbSet
            .AsNoTracking()
            .Include(s => s.User)
            .ThenInclude(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(s => s.TokenHash == tokenHash, cancellationToken);
    }

    public async Task<IReadOnlyList<Session>> GetActiveByUserIdAsync(Guid userId, DateTime utcNow, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(s => s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > utcNow)
            .ToListAsync(cancellationToken);
    }
}
