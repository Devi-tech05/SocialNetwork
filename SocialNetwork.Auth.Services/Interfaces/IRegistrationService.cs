using SocialNetwork.Auth.Contracts.Requests;
using SocialNetwork.Auth.Contracts.Responses;


namespace SocialNetwork.Auth.Services.Interfaces
{
    public interface  IRegistrationService
    {
        public Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct);

    }
}
