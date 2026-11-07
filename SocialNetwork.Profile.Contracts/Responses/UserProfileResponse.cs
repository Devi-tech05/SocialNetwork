namespace SocialNetwork.Profile.Contracts.Responses
{
    public record UserProfileResponse(
        string FirstName,
        string LastName,
        string? Description,
        string? AvatarUrl,
        DateOnly? DateOfBirth,
        string? City,
        string? Country,
        bool IsActive,
        DateTime RegisteredAt
    );
}
