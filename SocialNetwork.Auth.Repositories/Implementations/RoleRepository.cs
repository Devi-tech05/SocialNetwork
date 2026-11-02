using Microsoft.EntityFrameworkCore;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Repositories.Data;
using SocialNetwork.Auth.Entities.Interfaces;

namespace SocialNetwork.Auth.Repositories.Implementations;

public class RoleRepository : BaseRepository<Role>, IRoleRepository
{
    public RoleRepository(AuthDbContext context) : base(context)
    {
    }

    public Task<Role?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(r => r.Name == name, cancellationToken);
    }
}
