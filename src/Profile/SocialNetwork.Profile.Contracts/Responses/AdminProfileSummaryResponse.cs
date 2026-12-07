namespace SocialNetwork.Profile.Contracts.Responses
{
    // ადმინის სიის ერთი ჩანაწერი. IsActive-ით ადმინი ხედავს, ვინ არის დაბლოკილი.
    public sealed record AdminProfileSummaryResponse(
        Guid UserId,
        string FirstName,
        string LastName,
        string? AvatarUrl,
        bool IsActive,
        DateTime RegisteredAt
    );
}
