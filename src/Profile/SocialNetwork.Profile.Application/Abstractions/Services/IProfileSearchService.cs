using SocialNetwork.Profile.Contracts.Responses;

namespace SocialNetwork.Profile.Application.Abstractions.Services
{
    public interface IProfileSearchService
    {
        Task<PagedResponse<ProfileSummaryResponse>> SearchAsync(string? term, int page, CancellationToken ct);
    }
}
