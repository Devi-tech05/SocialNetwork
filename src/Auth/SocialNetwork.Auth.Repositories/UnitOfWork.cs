using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SocialNetwork.Auth.Entities.Exceptions;
using SocialNetwork.Auth.Entities.Interfaces;
using SocialNetwork.Auth.Repositories.Database;
using SocialNetwork.Auth.Repositories;

namespace SocialNetwork.Auth.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AuthDbContext _context;
    private IDbContextTransaction? _transaction;

    private IUserRepository? _users;
    private ISessionRepository? _sessions;
    private IRoleRepository? _roles;
    private IUserRoleRepository? _userRoles;
    private IOutboxMessageRepository? _outboxMessages;
    private IPendingRegistrationRepository? _pendingRegistrations;

    public UnitOfWork(AuthDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users => _users ??= new UserRepository(_context);

    public ISessionRepository Sessions => _sessions ??= new SessionRepository(_context);

    public IRoleRepository Roles => _roles ??= new RoleRepository(_context);

    public IUserRoleRepository UserRoles => _userRoles ??= new UserRoleRepository(_context);

    public IOutboxMessageRepository OutboxMessages => _outboxMessages ??= new OutboxMessageRepository(_context);

    public IPendingRegistrationRepository PendingRegistrations => _pendingRegistrations ??= new PendingRegistrationRepository(_context);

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

    private static bool IsUniqueViolation(DbUpdateException ex) =>
    ex.InnerException is SqlException { Number: 2601 or 2627 }; // 2601 დუპლიკატი ინდექსში, 2627 დუპლიკატი constraint-ში ან primary key-ში
}
