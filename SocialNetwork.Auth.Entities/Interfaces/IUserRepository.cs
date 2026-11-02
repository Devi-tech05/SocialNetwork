namespace SocialNetwork.Auth.Entities.Interfaces;

public interface IUserRepository : IBaseRepository<User>
{
    Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    Task<bool> ExistsByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);

    Task<User?> GetWithRolesAsync(Guid id, CancellationToken cancellationToken = default);

    Task RegisterFailedLoginAsync(Guid userId, int maxAttempts, DateTime lockoutUntil, CancellationToken ct = default);
}
