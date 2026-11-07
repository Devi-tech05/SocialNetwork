namespace SocialNetwork.Profile.Entities.Interfaces;

public interface IInboxMessageRepository : IBaseRepository<InboxMessage>
{
    Task<bool> IsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default);
}
