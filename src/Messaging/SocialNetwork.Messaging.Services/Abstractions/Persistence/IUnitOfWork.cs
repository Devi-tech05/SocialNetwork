namespace SocialNetwork.Messaging.Services.Abstractions.Persistence;

public interface IUnitOfWork
{
    IConversationRepository Conversations { get; }

    IMessageRepository Messages { get; }

    IFriendPairRepository FriendPairs { get; }

    IUserStatusRepository UserStatuses { get; }

    IOutboxMessageRepository OutboxMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);

    Task CommitTransactionAsync(CancellationToken cancellationToken = default);

    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);

    void DiscardPendingChanges();
}
