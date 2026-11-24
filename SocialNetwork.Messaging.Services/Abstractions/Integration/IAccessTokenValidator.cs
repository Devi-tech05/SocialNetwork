namespace SocialNetwork.Messaging.Services.Abstractions.Integration;

public interface IAccessTokenValidator
{
    Task<AuthenticatedUser?> ValidateAsync(string accessToken, CancellationToken cancellationToken = default);
}
