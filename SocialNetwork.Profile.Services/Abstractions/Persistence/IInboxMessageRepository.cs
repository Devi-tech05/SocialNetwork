using SocialNetwork.Profile.Entities;

namespace SocialNetwork.Profile.Services.Abstractions.Persistence;

public interface IInboxMessageRepository : IBaseRepository<InboxMessage>
{
    Task<bool> IsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default);
}
