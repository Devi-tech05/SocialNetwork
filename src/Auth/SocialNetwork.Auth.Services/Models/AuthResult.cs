namespace SocialNetwork.Auth.Services.Models;

// Internal result of login/register: carries the raw session token, which the API puts into a cookie.
public sealed record AuthResult(Guid UserId, string Token, DateTime ExpiresAt);
