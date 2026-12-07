namespace SocialNetwork.Auth.Contracts.Requests;

public sealed record LoginRequest
{
    public string? Email { get; init; }
    public string? Password { get; init; }
}
