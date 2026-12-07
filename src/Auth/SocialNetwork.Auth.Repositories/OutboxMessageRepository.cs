using Microsoft.EntityFrameworkCore;
using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Repositories.Database;
using SocialNetwork.Auth.Entities.Interfaces;

namespace SocialNetwork.Auth.Repositories;

public class OutboxMessageRepository : BaseRepository<OutboxMessage>, IOutboxMessageRepository
{
    public OutboxMessageRepository(AuthDbContext context) : base(context)
    {
    }

    public const int MaxAttempts = 10;

    public async Task<IReadOnlyList<OutboxMessage>> GetUnprocessedAsync(int take, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(m => m.ProcessedAt == null && m.Attempts < MaxAttempts)
            .OrderBy(m => m.OccurredAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
