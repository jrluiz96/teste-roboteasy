namespace RoboteasyChat.Application.Users.Commands.Logout;

public sealed record LogoutCommand(Guid UserId) : IRequest<ResponseBase>;
