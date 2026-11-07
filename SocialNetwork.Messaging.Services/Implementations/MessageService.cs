using SocialNetwork.Messaging.Contracts.Requests;
using SocialNetwork.Messaging.Contracts.Responses;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;
using SocialNetwork.Messaging.Services.Abstractions.Services;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Services.Implementations;

internal sealed class MessageService : MessagingServiceBase, IMessageService
{
    public const string DeletedMessagePlaceholder = "შეტყობინება წაშლილია";

    public MessageService(
        IUnitOfWork uow,
        IUserStatusProvider userStatus,
        IAdminAuditSink auditSink,
        TimeProvider timeProvider)
        : base(uow, userStatus, auditSink, timeProvider)
    {
    }

    public async Task<MessagePageResponse> GetHistoryAsync(
        Caller caller, Guid conversationId, long? beforeMessageId, CancellationToken ct)
    {
        var conversation = await LoadConversationAsync(conversationId, ct);

        var isModeratorView = RequireReadAccess(conversation, caller);

        if (beforeMessageId is not null
            && !await Uow.Messages.ExistsAsync(conversation.Id, beforeMessageId.Value, ct))
        {
            throw new NotFoundException("The message to page from was not found in this conversation.");
        }

        if (isModeratorView)
        {
            await AuditModeratorViewAsync(caller, conversation, ct);
        }

        var pageSize = MessagingLimits.HistoryPageSize;

        var records = await Uow.Messages.GetPageAsync(conversation.Id, beforeMessageId, pageSize + 1, ct);

        var messages = records
            .Take(pageSize)
            .Reverse()
            .Select(ToResponse)
            .ToList();

        return new MessagePageResponse(messages, HasMore: records.Count > pageSize);
    }

    public async Task<MessageResponse> SendAsync(
        Caller caller, Guid conversationId, SendMessageRequest request, CancellationToken ct)
    {
        var text = request.Text;

        if (string.IsNullOrWhiteSpace(text) || text.Length > MessagingLimits.MessageMaxLength)
        {
            throw Invalid(
                nameof(SendMessageRequest.Text),
                $"A message must contain 1 to {MessagingLimits.MessageMaxLength} characters and not only spaces.");
        }

        var conversation = await LoadConversationAsync(conversationId, ct);

        var otherUserId = conversation.GetOtherParticipant(caller.UserId)
            ?? throw new ForbiddenException("You are not a participant of this conversation.");

        await RequireActiveUserAsync(otherUserId, "Messages cannot be sent to a deactivated account.", ct);

        if (!await Uow.FriendPairs.ExistsAsync(UserPair.Create(caller.UserId, otherUserId), ct))
        {
            throw new ForbiddenException(
                "You are no longer friends. The history stays readable, but new messages cannot be sent.");
        }

        var message = new Message
        {
            ConversationId = conversation.Id,
            SenderId = caller.UserId,
            Text = text,
            CreatedAt = UtcNow
        };

        Uow.Messages.Add(message);
        await SaveAsync(auditEntry: null, ct);

        return new MessageResponse(message.Id, message.ConversationId, message.SenderId, message.Text, false, message.CreatedAt);
    }

    public async Task DeleteAsync(
        Caller caller, Guid conversationId, long messageId, DeleteMessageRequest? request, CancellationToken ct)
    {
        var conversation = await LoadConversationAsync(conversationId, ct);
        var isParticipant = conversation.IsParticipant(caller.UserId);

        if (!isParticipant && !caller.IsSuperAdmin)
        {
            throw new ForbiddenException("You do not have access to this conversation.");
        }

        var message = await Uow.Messages.GetAsync(conversation.Id, messageId, ct)
            ?? throw new NotFoundException("Message not found.");

        AdminAuditEntry? auditEntry = null;

        var isOwnMessageWithAccess = isParticipant && message.SenderId == caller.UserId;
        if (!isOwnMessageWithAccess)
        {
            if (!caller.IsSuperAdmin)
            {
                throw new ForbiddenException("You can only delete your own messages.");
            }

            var reason = request?.Reason?.Trim() ?? string.Empty;
            if (reason.Length is < MessagingLimits.ModerationReasonMinLength or > MessagingLimits.ModerationReasonMaxLength)
            {
                throw Invalid(
                    nameof(DeleteMessageRequest.Reason),
                    $"A moderation reason of {MessagingLimits.ModerationReasonMinLength} to " +
                    $"{MessagingLimits.ModerationReasonMaxLength} characters is required.");
            }

            auditEntry = CreateAuditEntry(caller, AdminAuditActions.DeleteMessage, MessageEntityType, message.Id.ToString(), reason);
        }

        if (message.IsDeleted)
        {
            return;
        }

        message.IsDeleted = true;

        await SaveAsync(auditEntry, ct);
    }

    private static MessageResponse ToResponse(MessageRecord record)
    {
        return new MessageResponse(
            record.Id,
            record.ConversationId,
            record.SenderId,
            record.IsDeleted ? DeletedMessagePlaceholder : record.Text!,
            record.IsDeleted,
            record.CreatedAt);
    }
}
