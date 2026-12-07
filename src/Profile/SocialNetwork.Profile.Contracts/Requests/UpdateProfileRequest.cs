namespace SocialNetwork.Profile.Contracts.Requests
{
    // UserId და IsActive აქ განზრახ არ არის: UserId token-დან მოდის, IsActive-ს მხოლოდ Auth ცვლის.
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
