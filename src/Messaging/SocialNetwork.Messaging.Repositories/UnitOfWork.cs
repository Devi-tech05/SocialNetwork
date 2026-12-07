using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SocialNetwork.Messaging.Repositories.Data;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private const int DuplicateIndexError = 2601;
    private const int DuplicateKeyError = 2627;
    private const int ConstraintError = 547;
    private const int DeadlockVictimError = 1205;

    private readonly MessagingDbContext _context;
    private IDbContextTransaction? _transaction;

    private readonly Lazy<IConversationRepository> _conversations;
    private readonly Lazy<IMessageRepository> _messages;
    private readonly Lazy<IFriendPairRepository> _friendPairs;
    private readonly Lazy<IUserStatusRepository> _userStatuses;
    private readonly Lazy<IOutboxMessageRepository> _outboxMessages;

    public UnitOfWork(MessagingDbContext context)
    {
        _context = context;

        _conversations = new Lazy<IConversationRepository>(() => new ConversationRepository(context));
        _messages = new Lazy<IMessageRepository>(() => new MessageRepository(context));
        _friendPairs = new Lazy<IFriendPairRepository>(() => new FriendPairRepository(context));
        _userStatuses = new Lazy<IUserStatusRepository>(() => new UserStatusRepository(context));
        _outboxMessages = new Lazy<IOutboxMessageRepository>(() => new OutboxMessageRepository(context));
    }

    public IConversationRepository Conversations => _conversations.Value;

    public IMessageRepository Messages => _messages.Value;

    public IFriendPairRepository FriendPairs => _friendPairs.Value;

    public IUserStatusRepository UserStatuses => _userStatuses.Value;

    public IOutboxMessageRepository OutboxMessages => _outboxMessages.Value;

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyConflictException("The data was changed by another request.", ex);
        }
        catch (DbUpdateException ex) when (SqlErrorNumber(ex) is DuplicateIndexError or DuplicateKeyError)
        {
            throw new DuplicateKeyException("A duplicate key error occurred.", ex);
        }
        catch (DbUpdateException ex) when (SqlErrorNumber(ex) == ConstraintError)
        {
            throw new ConstraintViolationException("The change violates a database constraint.", ex);
        }
        catch (DbUpdateException ex) when (SqlErrorNumber(ex) == DeadlockVictimError)
        {
            throw new ConcurrencyConflictException("The data was changed by another request.", ex);
        }
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
        {
            throw new InvalidOperationException("A transaction is already in progress.");
        }

        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            throw new InvalidOperationException("No transaction is in progress.");
        }

        try
        {
            await SaveChangesAsync(cancellationToken);
            await _transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await _transaction.RollbackAsync(CancellationToken.None);
            _context.ChangeTracker.Clear();
            throw;
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
        {
            return;
        }

        try
        {
            await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _transaction.DisposeAsync();
            _transaction = null;

            _context.ChangeTracker.Clear();
        }
    }

    public void DiscardPendingChanges()
    {
        _context.ChangeTracker.Clear();
    }

    private static int? SqlErrorNumber(DbUpdateException ex) => (ex.InnerException as SqlException)?.Number;
}
