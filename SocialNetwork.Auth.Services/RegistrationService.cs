using SocialNewtork.Auth.Contracts.Requests;
using SocialNewtork.Auth.Contracts.Responses;
using SocialNetwork.Auth.Services.Interfaces;
using System.Runtime.CompilerServices;
using SocialNetwork.Auth.Entities.Interfaces;

namespace SocialNetwork.Auth.Services
{
    public  class RegistrationService : IRegistrationService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _uow;
        private readonly IDateTimeProvider _timeProvider;

        private const int NameMinLength = 2;
        private const int NameMaxLength = 50;
        private const int EmailMaxLength = 256;
        private const int PasswordMinLength = 8;

        public RegistrationService(IPasswordHasher passwordHasher, IUnitOfWork uow, IDateTimeProvider timeProvider)
        {
            _passwordHasher = passwordHasher;
            _uow = uow;
            _timeProvider = timeProvider;
        }

        public Task<RegisterResponse> RegistAsync(RegisterRequest request)
        {
            throw new NotImplementedException();
        }

        public static void Validate(RegisterRequest request)
        {
            if(request.FirstName.Length < NameMinLength || request.FirstName.Length > NameMaxLength)
            {
                throw new ArgumentException($"First name must be between {NameMinLength} and {NameMaxLength} characters long.");
            }
        }
    }
}
