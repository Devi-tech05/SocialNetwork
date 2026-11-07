namespace SocialNetwork.Profile.Entities.Interfaces;

public interface IUnitOfWork
{
    IUserProfileRepository Profiles { get; }

    IInboxMessageRepository InboxMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
