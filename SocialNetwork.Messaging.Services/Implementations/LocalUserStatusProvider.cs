using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;

namespace SocialNetwork.Messaging.Services.Implementations;

internal sealed class LocalUserStatusProvider : IUserStatusProvider
{
    private readonly IUnitOfWork _uow;

    public LocalUserStatusProvider(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public Task<IReadOnlySet<Guid>> GetActiveUserIdsAsync(
        IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default)
    {
        return _uow.UserStatuses.GetActiveUserIdsAsync(userIds, cancellationToken);
    }
}
