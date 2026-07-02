using RoboteasyChat.Application.Messages.Commands.SendMessage;
using RoboteasyChat.Application.Messages.Queries.GetConversation;

namespace RoboteasyChat.Api.Controllers;

public sealed record SendMessageRequest(string? Message);

[Route("api/users/message")]
[Authorize]
public sealed class MessagesController(IMediator mediator) : BaseController(mediator)
{
    // The sender is always the authenticated user, resolved from the JWT via
    // ICurrentUserService inside the handler — there is no senderUserId in the
    // route, since it would just be a client-supplied value we'd have to ignore.
    [HttpPost("{recipientUserId:guid}")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Send(
        Guid recipientUserId,
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        var command = new SendMessageCommand(recipientUserId, request.Message);
        var response = await Mediator.Send(command, cancellationToken);
        return CustomResponse(response);
    }

    [HttpGet("{recipientUserId:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> GetConversation(Guid recipientUserId, CancellationToken cancellationToken)
    {
        var query = new GetConversationQuery(recipientUserId);
        var response = await Mediator.Send(query, cancellationToken);
        return CustomResponse(response);
    }
}
