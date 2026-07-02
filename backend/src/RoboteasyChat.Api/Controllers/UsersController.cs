using RoboteasyChat.Application.Users.Commands.RegisterUser;
using RoboteasyChat.Application.Users.Queries.ListUsers;

namespace RoboteasyChat.Api.Controllers;

[Route("api/users")]
public sealed class UsersController(IMediator mediator, ICurrentUserService currentUserService) : BaseController(mediator)
{
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult> Register([FromBody] RegisterUserCommand command, CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(command, cancellationToken);
        return CustomResponse(response);
    }

    [HttpGet]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> List(CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(new ListUsersQuery(currentUserService.UserId ?? Guid.Empty), cancellationToken);
        return CustomResponse(response);
    }
}
