namespace SocialNetwork.Auth.Entities.Interfaces;

public interface IUserRoleRepository : IBaseRepository<UserRole>
{
    Task<IReadOnlyList<string>> GetRoleNamesAsync(Guid userId, CancellationToken cancellationToken = default);
}
