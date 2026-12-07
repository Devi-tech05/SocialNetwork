namespace SocialNetwork.Auth.Contracts.Requests;

public sealed record VerifyEmailRequest(string? Email, string? Code);
