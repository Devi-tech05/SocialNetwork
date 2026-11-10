using Microsoft.EntityFrameworkCore;
using SocialNetwork.Profile.Entities;
using SocialNetwork.Profile.Services.Abstractions.Persistence;
using SocialNetwork.Profile.Repositories.Database;

namespace SocialNetwork.Profile.Repositories;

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
