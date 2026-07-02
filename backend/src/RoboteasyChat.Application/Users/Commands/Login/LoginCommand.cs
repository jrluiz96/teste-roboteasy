namespace RoboteasyChat.Application.Users.Commands.Login;

public sealed record LoginCommand(string? Login, string? Password) : IRequest<ResponseBase>;
