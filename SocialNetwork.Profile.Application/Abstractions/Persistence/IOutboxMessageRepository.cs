using SocialNetwork.Profile.Domain.Entities;

namespace SocialNetwork.Profile.Application.Abstractions.Persistence;

public interface IOutboxMessageRepository : IBaseRepository<OutboxMessage>
{
    Task<IReadOnlyList<OutboxMessage>> GetUnprocessedAsync(int take, CancellationToken cancellationToken = default);
}
