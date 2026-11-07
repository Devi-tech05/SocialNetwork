namespace SocialNetwork.Profile.Contracts.Responses
{
    public sealed record ProfileSummaryResponse(
        Guid UserId,
        string FirstName,
        string LastName,
        string? AvatarUrl,
        string? City
    );
}
