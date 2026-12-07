namespace SocialNetwork.Auth.Contracts.Responses;

public sealed record MeResponse(Guid UserId, string Email);
