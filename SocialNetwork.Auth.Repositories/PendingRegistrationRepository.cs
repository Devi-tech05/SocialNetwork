using Microsoft.EntityFrameworkCore;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Repositories.Database;
using SocialNetwork.Auth.Entities.Interfaces;

namespace SocialNetwork.Auth.Repositories;

public class PendingRegistrationRepository : BaseRepository<PendingRegistration>, IPendingRegistrationRepository
{
    public PendingRegistrationRepository(AuthDbContext context) : base(context)
    {
    }

    public Task<PendingRegistration?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken ct)
    {
        return DbSet.FirstOrDefaultAsync(p => p.NormalizedEmail == normalizedEmail, ct);
    }

    public Task DeleteExpiredAsync(DateTime now, CancellationToken ct)
    {
        return DbSet
            .Where(p => p.ExpiresAt <= now)
            .ExecuteDeleteAsync(ct);
    }
}
