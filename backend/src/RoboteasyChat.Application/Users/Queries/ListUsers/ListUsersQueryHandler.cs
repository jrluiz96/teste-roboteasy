using RoboteasyChat.Application.Users.Dtos;

namespace RoboteasyChat.Application.Users.Queries.ListUsers;

public sealed class ListUsersQueryHandler(IChatDbContext context) : IRequestHandler<ListUsersQuery, ResponseBase>
{
    public async Task<ResponseBase> Handle(ListUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await context.Users
            .Where(u => u.Id != request.CurrentUserId)
            .OrderByDescending(u => u.Logged)
            .ThenBy(u => u.Name)
            .Select(u => new UserDto(
                u.Id,
                u.Name,
                u.Login,
                u.Logged,
                context.Messages.Any(m =>
                    m.SenderUserId == u.Id && m.RecipientUserId == request.CurrentUserId && m.ReadAt == null)))
            .ToListAsync(cancellationToken);

        return new OkResponse<IReadOnlyCollection<UserDto>>(users);
    }
}
