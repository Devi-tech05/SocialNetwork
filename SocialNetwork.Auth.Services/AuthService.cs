using SocialNetwork.Auth.Contracts.Requests;
using SocialNetwork.Auth.Contracts.Responses;
using SocialNetwork.Auth.Entities.Enums;
using SocialNetwork.Auth.Entities.Interfaces;
using SocialNetwork.Auth.Services.Exceptions;
using SocialNetwork.Auth.Services.Interfaces;
using SocialNetwork.Auth.Services.Models;
using SocialNetwork.Auth.Services.Security;

namespace SocialNetwork.Auth.Services
{
    public class AuthService : IAuthService
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _uow;
        private readonly TimeProvider _timeProvider;

        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

        public AuthService(IPasswordHasher passwordHasher, IUnitOfWork uow, TimeProvider timeProvider)
        {
            _passwordHasher = passwordHasher;
            _uow = uow;
            _timeProvider = timeProvider;
        }

        public async Task<AuthResult> LoginAsync(LoginRequest request, CancellationToken ct)
        {
            var email = request.Email?.Trim() ?? string.Empty;

            if (email.Length == 0 || string.IsNullOrEmpty(request.Password))
            {
                throw new RequestValidateException(new Dictionary<string, string[]>
                {
                    [nameof(LoginRequest.Email)] = ["Email and password are required."]
                });
            }

            var timeNow = _timeProvider.GetUtcNow().UtcDateTime;

            var user = await _uow.Users.GetByNormalizedEmailAsync(email.ToUpperInvariant(), ct)
                ?? throw new UnauthorizedException("Invalid email or password.");

            if (user.LockoutEnd > timeNow)
            {
                throw new LockedException("Account is temporarily locked. Try again later.");
            }

            if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            {
                await _uow.Users.RegisterFailedLoginAsync(user.Id, MaxFailedAttempts, timeNow.Add(LockoutDuration), ct);
                throw new UnauthorizedException("Invalid email or password.");
            }

            if (!user.IsActive)
            {
                throw new ForbiddenException("Account is deactivated.");
            }

            user.AccessFailedCount = 0;
            user.LockoutEnd = null;

            var (session, token) = SessionTokens.CreateSession(user.Id, timeNow);
            await _uow.Sessions.AddAsync(session, ct);
            await _uow.SaveChangesAsync(ct);

            return new AuthResult(user.Id, token, session.ExpiresAt);
        }

        public async Task LogoutAsync(string? token, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(token))
            {
                return;
            }

            var tokenHash = SessionTokens.Hash(token);
            var session = await _uow.Sessions.FirstOrDefaultAsync(s => s.TokenHash == tokenHash, ct);

            if (session is null || session.RevokedAt is not null)
            {
                return;
            }

            session.RevokedAt = _timeProvider.GetUtcNow().UtcDateTime;
            session.RevokeReason = SessionRevokeReason.Logout;
            await _uow.SaveChangesAsync(ct);
        }

        public async Task<MeResponse> GetMeAsync(string? token, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(token))
            {
                throw new UnauthorizedException("Authentication is required.");
            }

            var timeNow = _timeProvider.GetUtcNow().UtcDateTime;

            var session = await _uow.Sessions.GetByTokenHashWithUserAsync(SessionTokens.Hash(token), ct);

            if (session is null || session.RevokedAt is not null || session.ExpiresAt <= timeNow || !session.User.IsActive)
            {
                throw new UnauthorizedException("Invalid or expired session.");
            }

            return new MeResponse(session.User.Id, session.User.Email);
        }
    }
}
