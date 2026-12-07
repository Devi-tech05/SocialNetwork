namespace SocialNetwork.Auth.Contracts.Responses;

public sealed record AuthResponse(Guid UserId, DateTime ExpiresAt);
