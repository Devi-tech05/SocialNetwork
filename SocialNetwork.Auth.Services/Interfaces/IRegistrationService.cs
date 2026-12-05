using SocialNetwork.Auth.Contracts.Requests;
using SocialNetwork.Auth.Contracts.Responses;
using SocialNetwork.Auth.Services.Models;

namespace SocialNetwork.Auth.Services.Interfaces
{
    public interface IRegistrationService
    {
        Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct);

        Task<AuthResult> ConfirmEmailAsync(VerifyEmailRequest request, CancellationToken ct);

        Task ResendCodeAsync(ResendCodeRequest request, CancellationToken ct);
    }
}
