using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using SocialNetwork.Messaging.Api.Authentication;
using SocialNetwork.Messaging.Contracts.Requests;
using SocialNetwork.Messaging.Contracts.Responses;
using SocialNetwork.Messaging.Services;
using SocialNetwork.Messaging.Services.Abstractions.Services;

namespace SocialNetwork.Messaging.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/conversations")]
[Produces("application/json")]
public sealed class ConversationsController : ControllerBase
{
    private readonly IConversationService _conversations;
    private readonly IMessageService _messages;

    public ConversationsController(IConversationService conversations, IMessageService messages)
    {
        _conversations = conversations;
        _messages = messages;
    }

    private Caller Caller => User.ToCaller();

    [HttpGet]
    public Task<IReadOnlyList<ConversationResponse>> List([FromQuery] int page = 1, CancellationToken cancellationToken = default)
    {
        return _conversations.ListMineAsync(Caller, page, cancellationToken);
    }

    [HttpGet("{conversationId:guid}")]
    public Task<ConversationResponse> Get(Guid conversationId, CancellationToken cancellationToken)
    {
        return _conversations.GetAsync(Caller, conversationId, cancellationToken);
    }

    [HttpPost("private")]
    public async Task<ActionResult<ConversationResponse>> OpenPrivate(
        OpenPrivateConversationRequest request, CancellationToken cancellationToken)
    {
        var result = await _conversations.OpenPrivateAsync(Caller, request, cancellationToken);

        return result.Created
            ? Created($"/api/v1/conversations/{result.Conversation.Id}", result.Conversation)
            : Ok(result.Conversation);
    }

    [HttpGet("{conversationId:guid}/messages")]
    public Task<MessagePageResponse> History(Guid conversationId, [FromQuery] long? before, CancellationToken cancellationToken)
    {
        return _messages.GetHistoryAsync(Caller, conversationId, before, cancellationToken);
    }

    [HttpPost("{conversationId:guid}/messages")]
    public async Task<ActionResult<MessageResponse>> Send(
        Guid conversationId, SendMessageRequest request, CancellationToken cancellationToken)
    {
        var message = await _messages.SendAsync(Caller, conversationId, request, cancellationToken);
        return Created($"/api/v1/conversations/{conversationId}/messages", message);
    }

    [HttpDelete("{conversationId:guid}/messages/{messageId:long}")]
    public async Task<IActionResult> DeleteMessage(
        Guid conversationId,
        long messageId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] DeleteMessageRequest? request,
        CancellationToken cancellationToken)
    {
        await _messages.DeleteAsync(Caller, conversationId, messageId, request, cancellationToken);
        return NoContent();
    }
}
