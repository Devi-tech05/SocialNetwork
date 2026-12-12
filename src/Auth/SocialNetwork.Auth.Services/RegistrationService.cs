using SocialNetwork.Auth.Contracts.Requests;
using SocialNetwork.Auth.Contracts.Responses;
using SocialNetwork.Auth.Services.Interfaces;
using SocialNetwork.Auth.Entities.Interfaces;
using SocialNetwork.Auth.Services.Exceptions;
using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Contracts.Events.Lifecycle;
using SocialNetwork.Auth.Entities.Exceptions;
using SocialNetwork.Auth.Services.Models;
using SocialNetwork.Auth.Services.Security;
using Microsoft.Extensions.Logging;
using SocialNetwork.Auth.Entities;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using SocialNetwork.Auth.Contracts.Authentication;
using SocialNetwork.Auth.Services.Localization;

namespace SocialNetwork.Auth.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _uow;
        private readonly TimeProvider _timeProvider;
        private readonly IEmailSender _emailSender;
        private readonly ILogger<RegistrationService> _logger;
        private readonly IStringLocalizer<EmailTexts> _localizer;
        private readonly IAccessTokenFactory _accessTokenFactory;
        private readonly JwtOptions _jwtOptions;

        private const int NameMinLength = 2;
        private const int NameMaxLength = 50;
        private const int EmailMaxLength = 256;
        private const int PasswordMinLength = 8;
        private const int MinAge = 13;
        private const int MaxCodeAttempts = 5;

        private static readonly TimeSpan PendingLifetime = TimeSpan.FromHours(24);
        private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(5);
        private static readonly TimeSpan ResendCooldown = TimeSpan.FromSeconds(40);

        public RegistrationService(IPasswordHasher passwordHasher, IUnitOfWork uow, TimeProvider timeProvider,
            IEmailSender emailSender, ILogger<RegistrationService> logger, IStringLocalizer<EmailTexts> localizer,
            IAccessTokenFactory accessTokenFactory, IOptions<JwtOptions> jwtOptions)
        {
            _passwordHasher = passwordHasher;
            _uow = uow;
            _timeProvider = timeProvider;
            _emailSender = emailSender;
            _logger = logger;
            _localizer = localizer;
            _accessTokenFactory = accessTokenFactory;
            _jwtOptions = jwtOptions.Value;
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct)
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

            await _uow.PendingRegistrations.DeleteExpiredAsync(timeNow, ct);

            var pending = await _uow.PendingRegistrations.GetByNormalizedEmailAsync(normizedEmail, ct);
            if (pending is null)
            {
                pending = new PendingRegistration { NormalizedEmail = normizedEmail };
                await _uow.PendingRegistrations.AddAsync(pending, ct);
            }

            pending.Email = email;
            pending.PasswordHash = _passwordHasher.Hash(request.Password!);
            pending.FirstName = firstName;
            pending.LastName = lastName;
            pending.DateOfBirth = request.DateOfBirth!.Value;
            pending.CreatedAt = timeNow;
            pending.ExpiresAt = timeNow.Add(PendingLifetime);

            var code = SetNewCode(pending, timeNow);

            try
            {
                await _uow.SaveChangesAsync(ct);
            }
            catch (DuplicateKeyException)
            {
                // A concurrent request for the same email inserted the row first and sends its own code.
                return new RegisterResponse(email);
            }

            await SendCodeAsync(pending, code, ct);

            return new RegisterResponse(email);
        }

        public async Task<AuthResult> ConfirmEmailAsync(VerifyEmailRequest request, CancellationToken ct)
        {
            var timeNow = _timeProvider.GetUtcNow().UtcDateTime;
            var pending = await FindPendingAsync(request.Email, ct);

            if (pending is null || pending.ExpiresAt <= timeNow || pending.CodeExpiresAt <= timeNow
                || pending.Attempts >= MaxCodeAttempts)
            {
                throw InvalidCode();
            }

            if (!CryptographicOperations.FixedTimeEquals(HashCode(request.Code?.Trim() ?? string.Empty), pending.CodeHash))
            {
                pending.Attempts++;
                await _uow.SaveChangesAsync(ct);
                throw InvalidCode();
            }

            if (await _uow.Users.ExistsByNormalizedEmailAsync(pending.NormalizedEmail, ct))
            {
                throw new ConflictException("Email is already in use.");
            }

            var userRole = await _uow.Roles.GetByNameAsync(RoleNames.User, ct)
                ?? throw new InvalidOperationException($"Role {RoleNames.User} not found.");

            var user = new User
            {
                Email = pending.Email,
                NormalizedEmail = pending.NormalizedEmail,
                PasswordHash = pending.PasswordHash,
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
                Payload = JsonSerializer.Serialize(new UserRegisteredEvent(user.Id, pending.FirstName, pending.LastName, pending.DateOfBirth, timeNow)),
                OccurredAt = timeNow
            }, ct);

            var (session, refreshToken) = SessionTokens.CreateSession(user.Id, timeNow, _jwtOptions.RefreshTokenLifetime);
            await _uow.Sessions.AddAsync(session, ct);

            _uow.PendingRegistrations.Remove(pending);

            try
            {
                await _uow.SaveChangesAsync(ct);
            }
            catch (DuplicateKeyException)
            {
                throw new ConflictException("Email is already in use.");
            }

            var accessToken = _accessTokenFactory.Create(user, [userRole.Name]);

            return new AuthResult(user.Id, accessToken.Value, accessToken.ExpiresAt, refreshToken);
        }

        public async Task ResendCodeAsync(ResendCodeRequest request, CancellationToken ct)
        {
            var timeNow = _timeProvider.GetUtcNow().UtcDateTime;
            var pending = await FindPendingAsync(request.Email, ct);

            // Silent returns: the response must not reveal whether a registration exists.
            if (pending is null || pending.ExpiresAt <= timeNow || pending.CodeSentAt > timeNow - ResendCooldown)
            {
                return;
            }

            var code = SetNewCode(pending, timeNow);
            await _uow.SaveChangesAsync(ct);

            await SendCodeAsync(pending, code, ct);
        }

        private async Task<PendingRegistration?> FindPendingAsync(string? email, CancellationToken ct)
        {
            var trimmed = email?.Trim() ?? string.Empty;

            return trimmed.Length == 0
                ? null
                : await _uow.PendingRegistrations.GetByNormalizedEmailAsync(trimmed.ToUpperInvariant(), ct);
        }

        private static string SetNewCode(PendingRegistration pending, DateTime timeNow)
        {
            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");

            pending.CodeHash = HashCode(code);
            pending.CodeSentAt = timeNow;
            pending.CodeExpiresAt = timeNow.Add(CodeLifetime);
            pending.Attempts = 0;

            return code;
        }

        private async Task SendCodeAsync(PendingRegistration pending, string code, CancellationToken ct)
        {
            try
            {
                await _emailSender.SendAsync(
                    pending.Email,
                    _localizer["VerifySubject"],
                    _localizer["VerifyBody", code, CodeLifetime.TotalMinutes],
                    ct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send the verification email for pending registration {PendingRegistrationId}.", pending.Id);
            }
        }

        private static byte[] HashCode(string code) => SHA256.HashData(Encoding.UTF8.GetBytes(code));

        private static RequestValidateException InvalidCode() => new(new Dictionary<string, string[]>
        {
            [nameof(VerifyEmailRequest.Code)] = ["Invalid or expired code."]
        });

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
