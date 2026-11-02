using Microsoft.EntityFrameworkCore;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Repositories.Data;
using SocialNetwork.Auth.Entities.Interfaces;

namespace SocialNetwork.Auth.Repositories.Implementations;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(AuthDbContext context) : base(context)
    {
    }

    public Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);
    }

    public Task<bool> ExistsByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return DbSet.AnyAsync(u => u.NormalizedEmail == normalizedEmail, cancellationToken);
    }

    public Task<User?> GetWithRolesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return DbSet
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
}
