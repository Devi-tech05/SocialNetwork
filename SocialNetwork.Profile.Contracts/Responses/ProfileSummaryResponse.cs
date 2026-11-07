namespace SocialNetwork.Profile.Contracts.Responses
{
    // ძიების შედეგის ერთი ჩანაწერი. UserId-ით MVC სრულ პროფილზე გადადის.
    public sealed record ProfileSummaryResponse(
        Guid UserId,
        string FirstName,
        string LastName,
        string? AvatarUrl,
        string? City
    );
}
