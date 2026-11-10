using SocialNetwork.Profile.Contracts.Requests;
using SocialNetwork.Profile.Contracts.Responses;

namespace SocialNetwork.Profile.Application.Abstractions.Services
{
    public interface IProfileService
    {
        Task<UserProfileResponse> GetUserProfileAsync(Guid userId, CancellationToken ct);

        Task<UserProfileResponse> UpdateMyAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct);
    }
}
