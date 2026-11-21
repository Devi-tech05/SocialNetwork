namespace SocialNetwork.Auth.Contracts.Requests;

public sealed record RegisterRequest
{
    public string? Email { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public string? Password { get; init; }
    public string? ConfirmPassword { get; init; }
    public DateOnly? DateOfBirth { get; init; }
}
