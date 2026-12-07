namespace SocialNetwork.Auth.Entities.Interfaces;

public interface IPendingRegistrationRepository : IBaseRepository<PendingRegistration>
{
    Task<PendingRegistration?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken ct);

    /// <summary>Deletes expired registrations immediately, without waiting for SaveChanges.</summary>
    Task DeleteExpiredAsync(DateTime now, CancellationToken ct);
}
