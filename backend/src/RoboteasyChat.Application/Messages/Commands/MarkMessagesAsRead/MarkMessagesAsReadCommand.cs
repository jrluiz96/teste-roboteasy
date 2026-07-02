namespace RoboteasyChat.Application.Messages.Commands.MarkMessagesAsRead;

public sealed record MarkMessagesAsReadCommand(Guid ReaderUserId, Guid SenderUserId) : IRequest<ResponseBase>;
