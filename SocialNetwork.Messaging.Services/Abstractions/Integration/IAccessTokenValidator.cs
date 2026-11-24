namespace SocialNetwork.Messaging.Api.Authentication;

public interface IAccessTokenValidator
{
    Task<AuthenticatedUser?> ValidateAsync(string accessToken, CancellationToken cancellationToken = default);
}
