using SocialNetwork.Messaging.Contracts.Requests;
using SocialNetwork.Messaging.Contracts.Responses;

namespace SocialNetwork.Messaging.Services.Abstractions.Services;

public interface IConversationService
{
    Task<OpenPrivateConversationResult> OpenPrivateAsync(Caller caller, OpenPrivateConversationRequest request, CancellationToken ct);

    Task<ConversationResponse> GetAsync(Caller caller, Guid conversationId, CancellationToken ct);

    Task<IReadOnlyList<ConversationResponse>> ListMineAsync(Caller caller, int page, CancellationToken ct);
}
