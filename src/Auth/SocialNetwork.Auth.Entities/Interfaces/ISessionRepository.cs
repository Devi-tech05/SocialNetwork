using SocialNetwork.Auth.Entities.Enums;

namespace SocialNetwork.Auth.Entities.Interfaces;

public interface ISessionRepository : IBaseRepository<Session>
{
    /// <summary>Loads the session with its user and the user's roles, for token validation.</summary>
    Task<Session?> GetByTokenHashWithUserAsync(byte[] tokenHash, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Session>> GetActiveByUserIdAsync(Guid userId, DateTime utcNow, CancellationToken cancellationToken = default);

    // აბრუნებს true-ს, თუ სესია ამ გამოძახებამ გააუქმა; false-ს, თუ უკვე გაუქმებული იყო
    Task<bool> TryRevokeAsync(Guid sessionId, DateTime utcNow, SessionRevokeReason reason, CancellationToken ct = default);
}
