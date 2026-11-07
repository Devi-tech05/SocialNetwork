using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Services.Abstractions.Persistence;

public interface IConversationRepository
{
    Task<Conversation?> GetAsync(Guid conversationId, CancellationToken cancellationToken = default);

    Task<Conversation?> GetByPairAsync(UserPair pair, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Conversation>> GetPageForUserAsync(Guid userId, int skip, int take, CancellationToken cancellationToken = default);

    void Add(Conversation conversation);
}
