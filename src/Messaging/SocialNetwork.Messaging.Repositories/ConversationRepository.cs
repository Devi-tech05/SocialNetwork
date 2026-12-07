using Microsoft.EntityFrameworkCore;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Repositories.Data;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly MessagingDbContext _context;

    public ConversationRepository(MessagingDbContext context)
    {
        _context = context;
    }

    public Task<Conversation?> GetAsync(Guid conversationId, CancellationToken cancellationToken = default)
    {
        return _context.Conversations.FirstOrDefaultAsync(c => c.Id == conversationId, cancellationToken);
    }

    public Task<Conversation?> GetByPairAsync(UserPair pair, CancellationToken cancellationToken = default)
    {
        var lowId = pair.LowId;
        var highId = pair.HighId;

        return _context.Conversations.FirstOrDefaultAsync(
            c => c.PrivateUserLowId == lowId && c.PrivateUserHighId == highId, cancellationToken);
    }

    public async Task<IReadOnlyList<Conversation>> GetPageForUserAsync(
        Guid userId, int skip, int take, CancellationToken cancellationToken = default)
    {
        return await _context.Conversations
            .AsNoTracking()
            .Where(c => c.PrivateUserLowId == userId || c.PrivateUserHighId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public void Add(Conversation conversation)
    {
        _context.Conversations.Add(conversation);
    }
}
