namespace SocialNetwork.Messaging.Contracts.Responses;

public sealed record MessagePageResponse(
    IReadOnlyList<MessageResponse> Messages,
    bool HasMore
);
