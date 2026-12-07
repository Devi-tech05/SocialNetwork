using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SocialNetwork.Profile.Application.Exceptions;
using SocialNetwork.Profile.Application.Abstractions.Persistence;
using SocialNetwork.Profile.Infrastructure.Persistence.Repositories;

namespace SocialNetwork.Profile.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly ProfileDbContext _context;
    private IDbContextTransaction? _transaction;

    private readonly Lazy<IUserProfileRepository> _profiles;
    private readonly Lazy<IInboxMessageRepository> _inboxMessages;
    private readonly Lazy<IOutboxMessageRepository> _outboxMessages;

    public UnitOfWork(ProfileDbContext context)
    {
        _context = context;

        _profiles = new Lazy<IUserProfileRepository>(() => new UserProfileRepository(context));
        _inboxMessages = new Lazy<IInboxMessageRepository>(() => new InboxMessageRepository(context));
        _outboxMessages = new Lazy<IOutboxMessageRepository>(() => new OutboxMessageRepository(context));
    }

    public IUserProfileRepository Profiles => _profiles.Value;

    public IInboxMessageRepository InboxMessages => _inboxMessages.Value;

    public IOutboxMessageRepository OutboxMessages => _outboxMessages.Value;

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            throw new DuplicateKeyException("A duplicate key error occurred.", ex);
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
            await _transaction.RollbackAsync(cancellationToken);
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

        await _transaction.RollbackAsync(cancellationToken);
        await _transaction.DisposeAsync();
        _transaction = null;
    }

    // 2601 დუპლიკატი ინდექსში, 2627 დუპლიკატი constraint-ში ან primary key-ში
    private static bool IsUniqueViolation(DbUpdateException ex) =>
        ex.InnerException is SqlException { Number: 2601 or 2627 };
}
