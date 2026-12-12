using Microsoft.EntityFrameworkCore;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Entities.Enums;
using SocialNetwork.Auth.Repositories.Database;
using SocialNetwork.Auth.Entities.Interfaces;

namespace SocialNetwork.Auth.Repositories;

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

    public async Task<bool> TryRevokeAsync(Guid sessionId, DateTime utcNow, SessionRevokeReason reason, CancellationToken ct = default)
    {
        // ერთი პირობითი UPDATE: პარალელური მოთხოვნებიდან მხოლოდ ერთი შეცვლის ხაზს
        var affected = await DbSet
            .Where(s => s.Id == sessionId && s.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(s => s.RevokedAt, utcNow)
                .SetProperty(s => s.RevokeReason, reason), ct);

        return affected == 1;
    }

    public async Task<IReadOnlyList<Session>> GetActiveByUserIdAsync(Guid userId, DateTime utcNow, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(s => s.UserId == userId && s.RevokedAt == null && s.ExpiresAt > utcNow)
            .ToListAsync(cancellationToken);
    }
}
