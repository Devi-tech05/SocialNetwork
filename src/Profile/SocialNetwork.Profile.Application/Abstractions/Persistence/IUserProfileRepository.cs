using SocialNetwork.Profile.Domain.Entities;

namespace SocialNetwork.Profile.Application.Abstractions.Persistence;

public interface IUserProfileRepository : IBaseRepository<UserProfile>
{
    Task<IReadOnlyList<UserProfile>> SearchActiveAsync(string term, int skip, int take, CancellationToken cancellationToken = default);

    Task<int> CountActiveAsync(string term, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserProfile>> SearchAllAsync(string? term, bool? isActive, int skip, int take, CancellationToken cancellationToken = default);

    Task<int> CountAllAsync(string? term, bool? isActive, CancellationToken cancellationToken = default);
}
