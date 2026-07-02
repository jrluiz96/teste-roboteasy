namespace RoboteasyChat.Application.Messages.Dtos;

public sealed record MessagesReadDto(Guid ReadByUserId, DateTime ReadAt);
