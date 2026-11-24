using SocialNetwork.Messaging.Entities;
using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Messaging.Services.Abstractions.Persistence;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Services.Implementations;

internal abstract class MessagingServiceBase
{
    protected const string ConversationEntityType = "Conversation";
    protected const string MessageEntityType = "Message";

    protected MessagingServiceBase(
        IUnitOfWork uow,
        IAdminAuditSink auditSink,
        TimeProvider timeProvider)
    {
        Uow = uow;
        AuditSink = auditSink;
        TimeProvider = timeProvider;
    }

    protected IUnitOfWork Uow { get; }

    protected IAdminAuditSink AuditSink { get; }

    protected TimeProvider TimeProvider { get; }

    protected DateTime UtcNow => TimeProvider.GetUtcNow().UtcDateTime;

    protected async Task<Conversation> LoadConversationAsync(Guid conversationId, CancellationToken ct)
    {
        return await Uow.Conversations.GetAsync(conversationId, ct)
            ?? throw new NotFoundException("Conversation not found.");
    }

    // Throws when the caller may not read the conversation. Returns true when access is granted only because the
    // caller is a SuperAdmin outside the conversation: that moderator view must be audited.
    protected static bool RequireReadAccess(Conversation conversation, Caller caller)
    {
        if (conversation.IsParticipant(caller.UserId))
        {
            return false;
        }

        if (caller.IsSuperAdmin)
        {
            return true;
        }

        throw new ForbiddenException("You do not have access to this conversation.");
    }

    protected Task AuditModeratorViewAsync(Caller caller, Conversation conversation, CancellationToken ct)
    {
        return AuditSink.RecordAsync(
            CreateAuditEntry(caller, AdminAuditActions.ViewConversation, ConversationEntityType, conversation.Id.ToString()),
            ct);
    }

    protected async Task RequireActiveUserAsync(Guid userId, string message, CancellationToken ct)
    {
        var activeIds = await Uow.UserStatuses.GetActiveUserIdsAsync([userId], ct);

        if (!activeIds.Contains(userId))
        {
            throw new ForbiddenException(message);
        }
    }

    protected AdminAuditEntry CreateAuditEntry(
        Caller caller, string action, string entityType, string entityId, string? reason = null)
    {
        return new AdminAuditEntry(caller.UserId, action, entityType, entityId, reason, UtcNow);
    }

    protected static RequestValidateException Invalid(string field, string message)
    {
        return new RequestValidateException(new Dictionary<string, string[]> { [field] = [message] });
    }

    protected async Task SaveAsync(AdminAuditEntry? auditEntry, CancellationToken ct)
    {
        if (auditEntry is null)
        {
            await SaveChangesAsync(ct);
            return;
        }

        await Uow.BeginTransactionAsync(ct);

        try
        {
            await SaveChangesAsync(ct);
            await AuditSink.RecordAsync(auditEntry, ct);
            await Uow.CommitTransactionAsync(ct);
        }
        catch
        {
            await Uow.RollbackTransactionAsync(CancellationToken.None);
            throw;
        }
    }

    private async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await Uow.SaveChangesAsync(ct);
        }
        catch (ConcurrencyConflictException)
        {
            throw new ConflictException("The conversation was changed by another request. Reload it and try again.");
        }
        catch (DuplicateKeyException)
        {
            throw new ConflictException("The record already exists.");
        }
        catch (ConstraintViolationException)
        {
            throw new ConflictException("The change breaks a conversation rule.");
        }
    }
}
