using Microsoft.EntityFrameworkCore.Storage;
using SocialNetwork.Auth.Repositories.Data;
using SocialNetwork.Auth.Entities.Interfaces;

namespace SocialNetwork.Auth.Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly AuthDbContext _context;
    private IDbContextTransaction? _transaction;

    private IUserRepository? _users;
    private ISessionRepository? _sessions;
    private IRoleRepository? _roles;
    private IUserRoleRepository? _userRoles;
    private IOutboxMessageRepository? _outboxMessages;

    public UnitOfWork(AuthDbContext context)
    {
        _context = context;
    }

    // Repositories are created on first access and reused for the lifetime of this unit of work.
    public IUserRepository Users => _users ??= new UserRepository(_context);

    public ISessionRepository Sessions => _sessions ??= new SessionRepository(_context);

    public IRoleRepository Roles => _roles ??= new RoleRepository(_context);

    public IUserRoleRepository UserRoles => _userRoles ??= new UserRoleRepository(_context);

    public IOutboxMessageRepository OutboxMessages => _outboxMessages ??= new OutboxMessageRepository(_context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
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
            await _context.SaveChangesAsync(cancellationToken);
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
}
