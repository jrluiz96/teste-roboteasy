namespace RoboteasyChat.Application.Users.Queries.ListUsers;

public sealed record ListUsersQuery(Guid CurrentUserId) : IRequest<ResponseBase>;
