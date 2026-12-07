using Microsoft.EntityFrameworkCore;
using SocialNetwork.Profile.Domain.Entities;
using SocialNetwork.Profile.Application.Abstractions.Persistence;
using SocialNetwork.Profile.Infrastructure.Persistence;

namespace SocialNetwork.Profile.Infrastructure.Persistence.Repositories;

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

    public async Task<IReadOnlyList<UserProfile>> SearchAllAsync(string? term, bool? isActive, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await AdminMatching(term, isActive)
            .AsNoTracking()
            .OrderBy(p => p.FirstName)
            .ThenBy(p => p.LastName)
            .ThenBy(p => p.UserId)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountAllAsync(string? term, bool? isActive, CancellationToken cancellationToken = default)
    {
        return AdminMatching(term, isActive).CountAsync(cancellationToken);
    }

    private IQueryable<UserProfile> ActiveMatching(string term)
    {
        return DbSet.Where(p => p.IsActive && (p.FirstName.Contains(term) || p.LastName.Contains(term)));
    }

    // term და isActive არჩევითია: null ნიშნავს, რომ ამ ნიშნით არ ვფილტრავთ.
    private IQueryable<UserProfile> AdminMatching(string? term, bool? isActive)
    {
        var query = DbSet.AsQueryable();

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }

        if (!string.IsNullOrEmpty(term))
        {
            query = query.Where(p => p.FirstName.Contains(term) || p.LastName.Contains(term));
        }

        return query;
    }
}
