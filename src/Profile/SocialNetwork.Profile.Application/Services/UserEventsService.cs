using SocialNetwork.Auth.Contracts.Events;
using SocialNetwork.Auth.Contracts.Events.Lifecycle;
using SocialNetwork.Profile.Application.Abstractions.Persistence;
using SocialNetwork.Profile.Application.Abstractions.Services;
using SocialNetwork.Profile.Application.Exceptions;
using SocialNetwork.Profile.Domain.Entities;

namespace SocialNetwork.Profile.Application.Implementations
{
    internal sealed class UserEventsService : IUserEventsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public UserEventsService(IUnitOfWork unitOfWork, TimeProvider timeProvider)
        {
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task HandleUserRegisteredAsync(Guid messageId, UserRegisteredEvent e, CancellationToken ct = default)
        {
            if (await _unitOfWork.InboxMessages.IsProcessedAsync(messageId, ct))
            {
                return;
            }

            await _unitOfWork.Profiles.AddAsync(new UserProfile
            {
                UserId = e.UserId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                DateOfBirth = e.DateOfBirth,
                RegisteredAt = e.RegisteredAt,
                IsActive = true
            }, ct);

            await AddInboxAsync(messageId, AuthEvents.RoutingKeys.UserRegistered, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
        public Task HandleUserDeactivatedAsync(Guid messageId, UserDeactivatedEvent e, CancellationToken ct = default)
            => SetActiveAsync(messageId, e.UserId, isActive: false, AuthEvents.RoutingKeys.UserDeactivated, ct);
        public Task HandleUserActivatedAsync(Guid messageId, UserActivatedEvent e, CancellationToken ct = default)
            => SetActiveAsync(messageId, e.UserId, isActive: true, AuthEvents.RoutingKeys.UserActivated, ct);
        private async Task SetActiveAsync(Guid messageId, Guid userId, bool isActive, string eventType, CancellationToken ct)
        {
            if (await _unitOfWork.InboxMessages.IsProcessedAsync(messageId, ct))
                return;

            var profile = await _unitOfWork.Profiles.GetByIdAsync(userId, ct)
                ?? throw new NotFoundException($"Profile '{userId}' not found.");

            profile.IsActive = isActive;

            await AddInboxAsync(messageId, eventType, ct);
            await _unitOfWork.SaveChangesAsync(ct);
        }
        private Task AddInboxAsync(Guid messageId, string type, CancellationToken ct)
            => _unitOfWork.InboxMessages.AddAsync(new InboxMessage
            {
                MessageId = messageId,
                Type = type,
                ProcessedAt = _timeProvider.GetUtcNow().UtcDateTime
            }, ct);
    }
}
