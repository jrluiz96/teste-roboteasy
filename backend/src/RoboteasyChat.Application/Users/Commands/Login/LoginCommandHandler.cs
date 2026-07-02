using RoboteasyChat.Application.Users.Dtos;

namespace RoboteasyChat.Application.Users.Commands.Login;

public sealed class LoginCommandHandler(
    IChatDbContext context,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IChatNotifier notifier)
    : IRequestHandler<LoginCommand, ResponseBase>
{
    public async Task<ResponseBase> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Login == request.Login, cancellationToken);

        if (user is null || !passwordHasher.Verify(user.PasswordHash, request.Password!))
        {
            return new UnauthorizedResponse("Login ou senha inválidos.");
        }

        user.MarkAsLogged();
        await context.SaveChangesAsync(cancellationToken);

        await notifier.NotifyUsersChangedAsync(cancellationToken);

        var token = jwtTokenService.GenerateToken(user);

        return new OkResponse<LoginResultDto>(
            new LoginResultDto(token.ExpiresInSeconds, "Bearer", token.AccessToken));
    }
}
