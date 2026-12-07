using SocialNetwork.Profile.Contracts.Responses;

namespace SocialNetwork.Profile.Application.Abstractions.Services
{
    public interface IAdminProfileService
    {
        Task<PagedResponse<AdminProfileSummaryResponse>> SearchAllAsync(string? term, bool? isActive, int page, CancellationToken ct = default);
    }
}
