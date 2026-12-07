using SocialNetwork.Profile.Domain.Entities;

namespace SocialNetwork.Profile.Application.Abstractions.Persistence;

public interface IInboxMessageRepository : IBaseRepository<InboxMessage>
{
    Task<bool> IsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default);
}
