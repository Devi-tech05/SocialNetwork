using SocialNetwork.Messaging.Contracts.Responses;

namespace SocialNetwork.Messaging.Services.Abstractions.Services;

public sealed record OpenPrivateConversationResult(ConversationResponse Conversation, bool Created);
