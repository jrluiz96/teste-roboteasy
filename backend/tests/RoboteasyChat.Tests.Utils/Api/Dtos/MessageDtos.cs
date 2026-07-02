namespace RoboteasyChat.Tests.Utils.Api.Dtos;

public sealed record SendMessageRequest(string? Message);

public sealed record MessageResponse(
    Guid Id,
    Guid SenderUserId,
    Guid RecipientUserId,
    string Content,
    DateTime CreatedAt,
    DateTime? ReadAt);
