namespace SocialNetwork.Messaging.Services.Abstractions.Services;

public interface IUserStatusUpdater
{
    Task<StateUpdateResult> ApplyUserStatusAsync(Guid userId, bool isActive, DateTime statusChangedAt, CancellationToken ct);
}
