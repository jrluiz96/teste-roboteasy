namespace RoboteasyChat.Application.Users.Dtos;

public sealed record UserDto(Guid Id, string Name, string Login, bool Logged, bool HasUnreadMessages);
