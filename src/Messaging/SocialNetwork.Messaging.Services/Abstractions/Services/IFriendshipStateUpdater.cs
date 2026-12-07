namespace SocialNetwork.Messaging.Services.Abstractions.Services;

public interface IFriendshipStateUpdater
{
    Task<StateUpdateResult> ApplyFriendshipAcceptedAsync(Guid firstUserId, Guid secondUserId, long version, CancellationToken ct);

    Task<StateUpdateResult> ApplyFriendshipEndedAsync(Guid firstUserId, Guid secondUserId, long version, CancellationToken ct);
}
