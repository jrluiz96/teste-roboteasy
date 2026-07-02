using RoboteasyChat.Application.Users.Dtos;
using RoboteasyChat.Domain.Users;

namespace RoboteasyChat.Application.Users.Commands.RegisterUser;

public sealed class RegisterUserCommandHandler(
    IChatDbContext context,
    IPasswordHasher passwordHasher,
    IChatNotifier notifier)
    : IRequestHandler<RegisterUserCommand, ResponseBase>
{
    public async Task<ResponseBase> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var loginAlreadyExists = await context.Users
            .AnyAsync(u => u.Login == request.Login, cancellationToken);

        if (loginAlreadyExists)
        {
            return new UnprocessableResponse(["Login já está em uso."]);
        }

        var user = User.Create(request.Name!, request.Login!, passwordHasher.Hash(request.Password!));

        if (request.Logged)
        {
            user.MarkAsLogged();
        }

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

        await notifier.NotifyUsersChangedAsync(cancellationToken);

        return new CreatedResponse<UserDto>(new UserDto(user.Id, user.Name, user.Login, user.Logged, HasUnreadMessages: false));
    }
}
