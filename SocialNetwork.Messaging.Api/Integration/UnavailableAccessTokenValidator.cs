using SocialNetwork.Messaging.Api.Authentication;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Api.Integration;

public sealed class UnavailableAccessTokenValidator : IAccessTokenValidator
{
    public Task<AuthenticatedUser?> ValidateAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        throw new DependencyUnavailableException("Token validation with the Auth service is not connected yet.");
    }
}
