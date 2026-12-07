using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Services.Abstractions.Persistence;

public interface IMessageRepository
{
    void Add(Message message);

    Task<Message?> GetAsync(Guid conversationId, long messageId, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid conversationId, long messageId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MessageRecord>> GetPageAsync(
        Guid conversationId, long? beforeMessageId, int take, CancellationToken cancellationToken = default);
}
