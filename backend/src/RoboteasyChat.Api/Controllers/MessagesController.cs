using RoboteasyChat.Application.Messages.Commands.SendMessage;
using RoboteasyChat.Application.Messages.Queries.GetConversation;

namespace RoboteasyChat.Api.Controllers;

public sealed record SendMessageRequest(string? Message);

[Route("api/users/message")]
[Authorize]
public sealed class MessagesController(IMediator mediator) : BaseController(mediator)
{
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
