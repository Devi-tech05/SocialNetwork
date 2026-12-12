namespace SocialNetwork.Auth.Services.Models;

public sealed record AccessToken(string Value, DateTime ExpiresAt);
