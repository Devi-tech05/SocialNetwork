using SocialNetwork.Auth.Contracts.Events.Lifecycle;

namespace SocialNetwork.Profile.Application.Abstractions.Services
{
    public interface IUserEventsService
    {
        public Task HandleUserRegisteredAsync(Guid messageId, UserRegisteredEvent e, CancellationToken ct = default);
        public Task HandleUserDeactivatedAsync(Guid messageId, UserDeactivatedEvent e, CancellationToken ct = default);
        public Task HandleUserActivatedAsync(Guid messageId, UserActivatedEvent e, CancellationToken ct = default);
    }
}
