using RoboteasyChat.Application.Common.Responses;

namespace RoboteasyChat.Api.Common;

[ApiController]
public abstract class BaseController(IMediator mediator) : ControllerBase
{
    protected readonly IMediator Mediator = mediator;

    protected ActionResult CustomResponse(ResponseBase response) => response switch
    {
        CreatedResponse created => StatusCode(StatusCodes.Status201Created, created.DataObj),
        OkResponse ok => StatusCode(StatusCodes.Status200OK, ok.DataObj),
        NoContentResponse => NoContent(),
        UnauthorizedResponse unauthorized => StatusCode(StatusCodes.Status401Unauthorized, new { message = unauthorized.Message }),
        UnprocessableResponse unprocessable => StatusCode(StatusCodes.Status422UnprocessableEntity, new { errors = unprocessable.Errors }),
        _ => StatusCode(StatusCodes.Status500InternalServerError),
    };
}
