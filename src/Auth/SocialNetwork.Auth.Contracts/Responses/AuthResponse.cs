namespace SocialNetwork.Auth.Contracts.Responses;

public sealed record AuthResponse(Guid UserId, string AccessToken, DateTime AccessTokenExpiresAt, string RefreshToken);
