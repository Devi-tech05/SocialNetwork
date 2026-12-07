namespace SocialNetwork.Messaging.Services.Abstractions.Persistence;

public sealed record MessageRecord(
    long Id,
    Guid ConversationId,
    Guid SenderId,
    string? Text,
    DateTime CreatedAt,
    bool IsDeleted);
