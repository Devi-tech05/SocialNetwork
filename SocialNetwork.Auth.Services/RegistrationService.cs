using SocialNetwork.Auth.Contracts.Requests;
using SocialNetwork.Auth.Contracts.Responses;
using SocialNetwork.Auth.Services.Interfaces;
using SocialNetwork.Auth.Entities.Interfaces;
using SocialNetwork.Auth.Services.Exceptions;
using System.Net.Mail;
using SocialNetwork.Auth.Entities.Constants;
using SocialNetwork.Auth.Entities;
using System.Text.Json;
using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Contracts.Events.Lifecycle;
using SocialNetwork.Auth.Entities.Exceptions;
using SocialNetwork.Auth.Services.Models;
using SocialNetwork.Auth.Services.Security;

namespace SocialNetwork.Auth.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _uow;
        private readonly TimeProvider _timeProvider;

        private const int NameMinLength = 2;
        private const int NameMaxLength = 50;
        private const int EmailMaxLength = 256;
        private const int PasswordMinLength = 8;
        private const int MinAge = 13;

        public RegistrationService(IPasswordHasher passwordHasher, IUnitOfWork uow, TimeProvider timeProvider)
        {
            _passwordHasher = passwordHasher;
            _uow = uow;
            _timeProvider = timeProvider;
        }

        public async Task<AuthResult> RegisterAsync(RegisterRequest request, CancellationToken ct)
        {
            var email = request.Email?.Trim() ?? string.Empty;
            var firstName = request.FirstName?.Trim() ?? string.Empty;
            var lastName = request.LastName?.Trim() ?? string.Empty;

            var timeNow = _timeProvider.GetUtcNow().UtcDateTime;

            Validate(email, request.Password, firstName, lastName, request.ConfirmPassword,
                request.DateOfBirth, DateOnly.FromDateTime(timeNow));

            var normizedEmail = email.ToUpperInvariant();
            if (await _uow.Users.ExistsByNormalizedEmailAsync(normizedEmail, ct))
            {
                throw new ConflictException("Email is already in use.");
            }

            var userRole = await _uow.Roles.GetByNameAsync(RoleNames.User, ct)
                ?? throw new InvalidOperationException($"Role {RoleNames.User} not found.");

            var user = new User
            {
                Email = email,
                NormalizedEmail = normizedEmail,
                PasswordHash = _passwordHasher.Hash(request.Password!),
                IsActive = true,
                MustChangePassword = false
            };

            await _uow.Users.AddAsync(user, ct);

            await _uow.UserRoles.AddAsync(new UserRole
            {
                UserId = user.Id,
                RoleId = userRole.Id,
                AssignedAt = timeNow
            }, ct);
            
            await _uow.OutboxMessages.AddAsync(new OutboxMessage
            {
                Type = AuthEvents.RoutingKeys.UserRegistered,
                UserId = user.Id,
                Payload = JsonSerializer.Serialize(new UserRegisteredEvent(user.Id, firstName, lastName, request.DateOfBirth!.Value, timeNow)),
                OccurredAt = timeNow
            }, ct);

            var (session, token) = SessionTokens.CreateSession(user.Id, timeNow);
            await _uow.Sessions.AddAsync(session, ct);

            try
            {
                await _uow.SaveChangesAsync(ct);
            } 
            catch (DuplicateKeyException)
            {
                throw new ConflictException("Email is already in use.");
            }

            return new AuthResult(user.Id, token, session.ExpiresAt);
        }

        public static void Validate(string email, string? password, string firstName, string lastName, string? confirmPassword,
            DateOnly? dateOfBirth, DateOnly today)
        {
            var errors = new Dictionary<string, string[]>();

            if (email.Length == 0 || email.Length > EmailMaxLength 
                || !MailAddress.TryCreate(email, out var parsed) || parsed.Address != email)
            {
                errors[nameof(RegisterRequest.Email)] = ["Invalid email address."];
            }

            if (string.IsNullOrEmpty(password) || password.Length < PasswordMinLength 
                || !password.Any(char.IsAsciiLetterUpper)
                || !password.Any(char.IsAsciiLetterLower)
                || !password.Any(char.IsAsciiDigit)
                || password.All(char.IsAsciiLetterOrDigit))
            {
                errors[nameof(RegisterRequest.Password)] = 
                    ["Password must be at least 8 characters long and contain at least one uppercase letter, one lowercase letter, one digit, and one special character."];
            }

            if (password != confirmPassword)
            {
                errors[nameof(RegisterRequest.ConfirmPassword)] = ["Passwords do not match."];
            }

            if (firstName.Length is > NameMaxLength or < NameMinLength)
            {
                errors[nameof(RegisterRequest.FirstName)] = ["First name must be between 2 and 50 characters long."];
            }

            if (lastName.Length is > NameMaxLength or < NameMinLength)
            {
                errors[nameof(RegisterRequest.LastName)] = ["Last name must be between 2 and 50 characters long."];
            }

            if (dateOfBirth is null)
            {
                errors[nameof(RegisterRequest.DateOfBirth)] = ["Date of birth is required."];
            }
            else if (dateOfBirth > today)
            {
                errors[nameof(RegisterRequest.DateOfBirth)] = ["Date of birth cannot be in the future."];
            }
            else if (dateOfBirth > today.AddYears(-MinAge))
            {
                errors[nameof(RegisterRequest.DateOfBirth)] = [$"You must be at least {MinAge} years old."];
            }

            if (errors.Count > 0)
            {
                throw new RequestValidateException(errors);
            }
        } 
    }
}
