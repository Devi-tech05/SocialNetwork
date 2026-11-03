using SocialNewtork.Auth.Contracts.Requests;
using SocialNewtork.Auth.Contracts.Responses;


namespace SocialNetwork.Auth.Services.Interfaces
{
    public interface  IRegistrationService
    {
        public Task<RegisterResponse> RegistAsync(RegisterRequest request, CancellationToken ct);

    }
}
