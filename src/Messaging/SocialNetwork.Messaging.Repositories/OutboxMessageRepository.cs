using Microsoft.EntityFrameworkCore;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Repositories.Data;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Repositories;

public class OutboxMessageRepository : IOutboxMessageRepository
{
    private readonly MessagingDbContext _context;

    public OutboxMessageRepository(MessagingDbContext context)
    {
        _context = context;
    }

    public void Add(OutboxMessage message)
    {
        _context.OutboxMessages.Add(message);
    }

    public async Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(
        int take, int maxAttempts, CancellationToken cancellationToken = default)
    {
        return await _context.OutboxMessages
            .Where(m => m.ProcessedAt == null && m.Attempts < maxAttempts)
            .OrderBy(m => m.OccurredAt)
            .ThenBy(m => m.Id)
            .Take(take)
            .ToListAsync(cancellationToken);
    }
}
