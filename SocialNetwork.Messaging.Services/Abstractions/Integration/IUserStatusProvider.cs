namespace SocialNetwork.Messaging.Services.Abstractions.Integration;

public interface IUserStatusProvider
{
    Task<IReadOnlySet<Guid>> GetActiveUserIdsAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken = default);
}
