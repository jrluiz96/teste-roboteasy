namespace RoboteasyChat.Application.Users.Commands.Logout;

public sealed class LogoutCommandHandler(IChatDbContext context, IChatNotifier notifier)
    : IRequestHandler<LogoutCommand, ResponseBase>
{
    public async Task<ResponseBase> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user is null)
        {
            return new UnauthorizedResponse();
        }

        user.MarkAsLoggedOut();
        await context.SaveChangesAsync(cancellationToken);

        await notifier.NotifyUsersChangedAsync(cancellationToken);

        return new OkResponse<object>(new { message = "Logout realizado com sucesso." });
    }
}
