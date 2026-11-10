using SocialNetwork.Profile.Contracts.Requests;
using SocialNetwork.Profile.Contracts.Responses;

namespace SocialNetwork.Profile.Services.Profiles
{
    public interface IProfileService
    {
        Task<UserProfileResponse> GetUserProfileAsync(Guid userId, CancellationToken ct);

        Task<UserProfileResponse> UpdateMyAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct);
    }
}
