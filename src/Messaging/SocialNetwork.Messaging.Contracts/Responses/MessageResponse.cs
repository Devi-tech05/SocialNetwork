namespace SocialNetwork.Messaging.Contracts.Responses;

public sealed record MessageResponse(
    long Id,
    Guid ConversationId,
    Guid SenderId,
    string Text,
    bool IsDeleted,
    DateTime CreatedAt
);
