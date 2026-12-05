namespace SocialNetwork.Auth.Entities.Interfaces;

public interface IUnitOfWork
{
    IUserRepository Users { get; }

    ISessionRepository Sessions { get; }

    IRoleRepository Roles { get; }

    IUserRoleRepository UserRoles { get; }

    IOutboxMessageRepository OutboxMessages { get; }

    IPendingRegistrationRepository PendingRegistrations { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
