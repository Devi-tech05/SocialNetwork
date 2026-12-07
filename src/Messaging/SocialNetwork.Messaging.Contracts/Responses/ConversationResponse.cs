namespace SocialNetwork.Messaging.Contracts.Responses;

public sealed record ConversationResponse(
    Guid Id,
    IReadOnlyList<Guid> ParticipantIds,
    DateTime CreatedAt
);
