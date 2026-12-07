using Microsoft.EntityFrameworkCore;
using SocialNetwork.Profile.Domain.Entities;
using SocialNetwork.Profile.Application.Abstractions.Persistence;
using SocialNetwork.Profile.Infrastructure.Persistence;

namespace SocialNetwork.Profile.Infrastructure.Persistence.Repositories;

public class InboxMessageRepository : BaseRepository<InboxMessage>, IInboxMessageRepository
{
    public InboxMessageRepository(ProfileDbContext context) : base(context)
    {
    }

    public Task<bool> IsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default)
    {
        return DbSet.AnyAsync(m => m.MessageId == messageId, cancellationToken);
    }
}
