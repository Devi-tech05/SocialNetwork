using SocialNetwork.Auth.Contracts.Requests;
using SocialNetwork.Auth.Contracts.Responses;
using SocialNetwork.Auth.Services.Models;

namespace SocialNetwork.Auth.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken ct);

        Task LogoutAsync(string? token, CancellationToken ct);

        Task<MeResponse> GetMeAsync(string? token, CancellationToken ct);
    }
}
