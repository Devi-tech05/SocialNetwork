namespace SocialNetwork.Auth.Entities.Interfaces;

public interface IOutboxMessageRepository : IBaseRepository<OutboxMessage>
{
    Task<IReadOnlyList<OutboxMessage>> GetUnprocessedAsync(int take, CancellationToken cancellationToken = default);
}
