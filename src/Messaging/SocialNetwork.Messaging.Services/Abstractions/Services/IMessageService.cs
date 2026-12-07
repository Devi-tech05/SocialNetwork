using SocialNetwork.Messaging.Contracts.Requests;
using SocialNetwork.Messaging.Contracts.Responses;

namespace SocialNetwork.Messaging.Services.Abstractions.Services;

public interface IMessageService
{
    Task<MessagePageResponse> GetHistoryAsync(Caller caller, Guid conversationId, long? beforeMessageId, CancellationToken ct);

    Task<MessageResponse> SendAsync(Caller caller, Guid conversationId, SendMessageRequest request, CancellationToken ct);

    Task DeleteAsync(Caller caller, Guid conversationId, long messageId, DeleteMessageRequest? request, CancellationToken ct);
}
