using Microsoft.Extensions.Options;
using SocialNetwork.Auth.Contracts.Authentication;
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
        private readonly IAccessTokenFactory _accessTokenFactory;
        private readonly JwtOptions _jwtOptions;

        private const int MaxFailedAttempts = 5;
        private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

        public AuthService(IPasswordHasher passwordHasher, IUnitOfWork uow, TimeProvider timeProvider,
            IAccessTokenFactory accessTokenFactory, IOptions<JwtOptions> jwtOptions)
        {
            _passwordHasher = passwordHasher;
            _uow = uow;
            _timeProvider = timeProvider;
            _accessTokenFactory = accessTokenFactory;
            _jwtOptions = jwtOptions.Value;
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
                await _uow.Users.AccessFailedAsync(user.Id, MaxFailedAttempts, timeNow.Add(LockoutDuration), ct);
                throw new UnauthorizedException("Invalid email or password.");
            }

            if (!user.IsActive)
            {
                throw new ForbiddenException("Account is deactivated.");
            }

            user.AccessFailedCount = 0;
            user.LockoutEnd = null;

            var roles = await _uow.UserRoles.GetRoleNamesAsync(user.Id, ct);

            var (session, refreshToken) = SessionTokens.CreateSession(user.Id, timeNow, _jwtOptions.RefreshTokenLifetime);
            await _uow.Sessions.AddAsync(session, ct);
            await _uow.SaveChangesAsync(ct);

            var accessToken = _accessTokenFactory.Create(user, roles);

            return new AuthResult(user.Id, accessToken.Value, accessToken.ExpiresAt, refreshToken);
        }

        public async Task<AuthResult> RefreshAsync(RefreshRequest request, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(request.RefreshToken))
            {
                throw InvalidRefreshToken();
            }

            var timeNow = _timeProvider.GetUtcNow().UtcDateTime;

            var session = await _uow.Sessions.GetByTokenHashWithUserAsync(SessionTokens.Hash(request.RefreshToken), ct);

            if (session is null ||
                session.RevokedAt is not null ||
                session.ExpiresAt <= timeNow ||
                !session.User.IsActive)
            {
                throw InvalidRefreshToken();
            }

            // თუ პარალელურმა მოთხოვნამ უკვე გააუქმა, ეს ტოკენი უკვე გამოყენებულია
            if (!await _uow.Sessions.TryRevokeAsync(session.Id, timeNow, SessionRevokeReason.Rotated, ct))
            {
                throw InvalidRefreshToken();
            }

            var (newSession, refreshToken) = SessionTokens.CreateSession(session.UserId, timeNow, _jwtOptions.RefreshTokenLifetime);
            await _uow.Sessions.AddAsync(newSession, ct);
            await _uow.SaveChangesAsync(ct);

            var roles = session.User.UserRoles.Select(ur => ur.Role.Name);
            var accessToken = _accessTokenFactory.Create(session.User, roles);

            return new AuthResult(session.UserId, accessToken.Value, accessToken.ExpiresAt, refreshToken);
        }

        public async Task LogoutAsync(string? refreshToken, CancellationToken ct)
        {
            if (string.IsNullOrEmpty(refreshToken))
            {
                return;
            }

            var tokenHash = SessionTokens.Hash(refreshToken);
            var session = await _uow.Sessions.FirstOrDefaultAsync(s => s.TokenHash == tokenHash, ct);

            if (session is null || session.RevokedAt is not null)
            {
                return;
            }

            session.RevokedAt = _timeProvider.GetUtcNow().UtcDateTime;
            session.RevokeReason = SessionRevokeReason.Logout;
            await _uow.SaveChangesAsync(ct);
        }

        public async Task<MeResponse> GetMeAsync(Guid userId, CancellationToken ct)
        {
            var user = await _uow.Users.GetByIdAsync(userId, ct);

            if (user is null || !user.IsActive)
            {
                throw new UnauthorizedException("Authentication is required.");
            }

            return new MeResponse(user.Id, user.Email);
        }

        private static UnauthorizedException InvalidRefreshToken() => new("Invalid or expired refresh token.");
    }
}
