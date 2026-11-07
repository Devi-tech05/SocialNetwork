using SocialNetwork.Messaging.Contracts.Requests;
using SocialNetwork.Messaging.Contracts.Responses;
using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;
using SocialNetwork.Messaging.Services.Abstractions.Services;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Services.Implementations;

internal sealed class ConversationService : MessagingServiceBase, IConversationService
{
    public ConversationService(
        IUnitOfWork uow,
        IUserStatusProvider userStatus,
        IAdminAuditSink auditSink,
        TimeProvider timeProvider)
        : base(uow, userStatus, auditSink, timeProvider)
    {
    }

    public async Task<OpenPrivateConversationResult> OpenPrivateAsync(
        Caller caller, OpenPrivateConversationRequest request, CancellationToken ct)
    {
        var otherUserId = request.UserId;

        if (otherUserId == Guid.Empty || otherUserId == caller.UserId)
        {
            throw Invalid(nameof(OpenPrivateConversationRequest.UserId), "Choose another user to start a private chat with.");
        }

        var pair = UserPair.Create(caller.UserId, otherUserId);

        var existing = await Uow.Conversations.GetByPairAsync(pair, ct);
        if (existing is not null)
        {
            return new OpenPrivateConversationResult(ToResponse(existing), Created: false);
        }

        await RequireActiveUserAsync(otherUserId, "Private chats can only be started with an active user.", ct);

        if (!await Uow.FriendPairs.ExistsAsync(pair, ct))
        {
            throw new ForbiddenException("Private chats can only be started between friends.");
        }

        var conversation = new Conversation
        {
            PrivateUserLowId = pair.LowId,
            PrivateUserHighId = pair.HighId,
            CreatedAt = UtcNow
        };

        Uow.Conversations.Add(conversation);

        try
        {
            await Uow.SaveChangesAsync(ct);
        }
        catch (DuplicateKeyException)
        {
            Uow.DiscardPendingChanges();

            var winner = await Uow.Conversations.GetByPairAsync(pair, ct)
                ?? throw new ConflictException("The private chat could not be created. Try again.");

            return new OpenPrivateConversationResult(ToResponse(winner), Created: false);
        }

        return new OpenPrivateConversationResult(ToResponse(conversation), Created: true);
    }

    public async Task<ConversationResponse> GetAsync(Caller caller, Guid conversationId, CancellationToken ct)
    {
        var conversation = await LoadConversationAsync(conversationId, ct);

        if (RequireReadAccess(conversation, caller))
        {
            await AuditModeratorViewAsync(caller, conversation, ct);
        }

        return ToResponse(conversation);
    }

    public async Task<IReadOnlyList<ConversationResponse>> ListMineAsync(Caller caller, int page, CancellationToken ct)
    {
        if (page < 1)
        {
            throw Invalid(nameof(page), "Page numbers start at 1.");
        }

        var pageSize = MessagingLimits.ConversationListPageSize;
        var conversations = await Uow.Conversations.GetPageForUserAsync(
            caller.UserId, (page - 1) * pageSize, pageSize, ct);

        return conversations.Select(ToResponse).ToList();
    }

    private static ConversationResponse ToResponse(Conversation conversation)
    {
        return new ConversationResponse(
            conversation.Id,
            [conversation.PrivateUserLowId, conversation.PrivateUserHighId],
            conversation.CreatedAt);
    }
}
