namespace SocialNetwork.Auth.Services.Models;

// Internal result of login/register/refresh: the access token and the raw refresh token.
public sealed record AuthResult(Guid UserId, string AccessToken, DateTime AccessTokenExpiresAt, string RefreshToken);
