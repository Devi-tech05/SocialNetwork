using SocialNetwork.Profile.Entities;

namespace SocialNetwork.Profile.Services.Abstractions.Persistence;

public interface IUserProfileRepository : IBaseRepository<UserProfile>
{
    /// <summary>აქტიური ანგარიშების ძიება სახელის ან გვარის ნაწილით, გვერდებად.</summary>
    Task<IReadOnlyList<UserProfile>> SearchActiveAsync(string term, int skip, int take, CancellationToken cancellationToken = default);

    Task<int> CountActiveAsync(string term, CancellationToken cancellationToken = default);
}
