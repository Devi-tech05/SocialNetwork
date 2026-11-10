using Microsoft.EntityFrameworkCore;
using SocialNetwork.Profile.Application.Abstractions.Persistence;
using SocialNetwork.Profile.Domain.Entities;

namespace SocialNetwork.Profile.Infrastructure.Persistence.Repositories;

public class OutboxMessageRepository : BaseRepository<OutboxMessage>, IOutboxMessageRepository
{
    public OutboxMessageRepository(ProfileDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<OutboxMessage>> GetUnprocessedAsync(int take, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(m => m.ProcessedAt == null)
            .OrderBy(m => m.OccurredAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
