using SocialNetwork.Messaging.Entities;

namespace SocialNetwork.Messaging.Services.Abstractions.Persistence;

public interface IUserStatusRepository
{
    Task<IReadOnlySet<Guid>> GetActiveUserIdsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default);

    Task<bool> HasStatusAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> TryAdvanceAsync(Guid userId, bool isActive, DateTime statusChangedAt, CancellationToken cancellationToken = default);

    void Add(UserStatusReplica status);
}
