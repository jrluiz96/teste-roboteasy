namespace RoboteasyChat.Application.Users.Commands.RegisterUser;

public sealed record RegisterUserCommand(string? Name, string? Login, string? Password, bool Logged)
    : IRequest<ResponseBase>;
