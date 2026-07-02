namespace RoboteasyChat.Application.Messages.Dtos;

public sealed record MessageDto(
    Guid Id,
    Guid SenderUserId,
    Guid RecipientUserId,
    string Content,
    DateTime CreatedAt,
    DateTime? ReadAt);
