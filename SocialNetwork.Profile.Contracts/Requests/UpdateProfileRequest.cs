namespace SocialNetwork.Profile.Contracts.Requests
{
    public sealed record UpdateProfileRequest(
        string FirstName,
        string LastName,
        string? Description,
        string? AvatarUrl,
        DateOnly? DateOfBirth,
        string? City,
        string? Country
    );
}
