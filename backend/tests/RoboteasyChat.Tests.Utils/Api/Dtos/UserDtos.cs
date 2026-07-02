namespace RoboteasyChat.Tests.Utils.Api.Dtos;

public sealed record RegisterUserRequest(string? Name, string? Login, string? Password, bool Logged);

public sealed record UserResponse(Guid Id, string Name, string Login, bool Logged, bool HasUnreadMessages);
