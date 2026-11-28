using SocialNetwork.Auth.Contracts.Requests;
using SocialNetwork.Auth.Services.Models;


namespace SocialNetwork.Auth.Services.Interfaces
{
    public interface  IRegistrationService
    {
        public Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken ct);

    }
}
