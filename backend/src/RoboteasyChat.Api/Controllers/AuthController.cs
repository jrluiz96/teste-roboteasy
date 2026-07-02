using RoboteasyChat.Application.Users.Commands.Login;
using RoboteasyChat.Application.Users.Commands.Logout;

namespace RoboteasyChat.Api.Controllers;

[Route("api")]
public sealed class AuthController(IMediator mediator, ICurrentUserService currentUserService) : BaseController(mediator)
{
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(command, cancellationToken);
        return CustomResponse(response);
    }

    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> Logout(CancellationToken cancellationToken)
    {
        var response = await Mediator.Send(new LogoutCommand(currentUserService.UserId ?? Guid.Empty), cancellationToken);
        return CustomResponse(response);
    }
}
