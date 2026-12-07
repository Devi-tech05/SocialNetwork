using Microsoft.EntityFrameworkCore;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Repositories.Data;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly MessagingDbContext _context;

    public MessageRepository(MessagingDbContext context)
    {
        _context = context;
    }

    public void Add(Message message)
    {
        _context.Messages.Add(message);
    }

    public Task<Message?> GetAsync(Guid conversationId, long messageId, CancellationToken cancellationToken = default)
    {
        return _context.Messages.FirstOrDefaultAsync(
            m => m.ConversationId == conversationId && m.Id == messageId, cancellationToken);
    }

    public Task<bool> ExistsAsync(Guid conversationId, long messageId, CancellationToken cancellationToken = default)
    {
        return _context.Messages.AnyAsync(
            m => m.ConversationId == conversationId && m.Id == messageId, cancellationToken);
    }

    public async Task<IReadOnlyList<MessageRecord>> GetPageAsync(
        Guid conversationId, long? beforeMessageId, int take, CancellationToken cancellationToken = default)
    {
        var query = _context.Messages.AsNoTracking().Where(m => m.ConversationId == conversationId);

        if (beforeMessageId is not null)
        {
            var cursor = await _context.Messages
                .Where(m => m.ConversationId == conversationId && m.Id == beforeMessageId.Value)
                .Select(m => new { m.CreatedAt, m.Id })
                .FirstOrDefaultAsync(cancellationToken);

            if (cursor is null)
            {
                return [];
            }

            query = query.Where(m =>
                m.CreatedAt < cursor.CreatedAt || (m.CreatedAt == cursor.CreatedAt && m.Id < cursor.Id));
        }

        return await query
            .OrderByDescending(m => m.CreatedAt)
            .ThenByDescending(m => m.Id)
            .Take(take)
            .Select(m => new MessageRecord(
                m.Id,
                m.ConversationId,
                m.SenderId,
                m.IsDeleted ? null : m.Text,
                m.CreatedAt,
                m.IsDeleted))
            .ToListAsync(cancellationToken);
    }
}
