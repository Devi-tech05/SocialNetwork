using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Api.Integration;

public sealed class UnavailableUserStatusProvider : IUserStatusProvider
{
    public Task<IReadOnlySet<Guid>> GetActiveUserIdsAsync(
        IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default)
    {
        throw new DependencyUnavailableException("User status from the Auth service is not connected yet.");
    }
}
