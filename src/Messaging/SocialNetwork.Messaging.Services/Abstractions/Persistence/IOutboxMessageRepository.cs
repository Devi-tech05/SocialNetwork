using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Services.Abstractions.Persistence;

public interface IOutboxMessageRepository
{
    void Add(OutboxMessage message);

    Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(int take, int maxAttempts, CancellationToken cancellationToken = default);
}
