using Microsoft.EntityFrameworkCore;
using SocialNetwork.Profile.Entities;
using SocialNetwork.Profile.Services.Abstractions.Persistence;
using SocialNetwork.Profile.Repositories.Database;

namespace SocialNetwork.Profile.Repositories;

public class UserProfileRepository : BaseRepository<UserProfile>, IUserProfileRepository
{
    public UserProfileRepository(ProfileDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<UserProfile>> SearchActiveAsync(string term, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await ActiveMatching(term)
            .AsNoTracking()
            .OrderBy(p => p.FirstName)
            .ThenBy(p => p.LastName)
            .ThenBy(p => p.UserId)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountActiveAsync(string term, CancellationToken cancellationToken = default)
    {
        return ActiveMatching(term).CountAsync(cancellationToken);
    }

    private IQueryable<UserProfile> ActiveMatching(string term)
    {
        return DbSet.Where(p => p.IsActive && (p.FirstName.Contains(term) || p.LastName.Contains(term)));
    }
}
