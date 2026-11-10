using SocialNetwork.Profile.Entities;

namespace SocialNetwork.Profile.Services.Abstractions.Persistence;

public interface IUserProfileRepository : IBaseRepository<UserProfile>
{
    Task<IReadOnlyList<UserProfile>> SearchActiveAsync(string term, int skip, int take, CancellationToken cancellationToken = default);

    Task<int> CountActiveAsync(string term, CancellationToken cancellationToken = default);
}
