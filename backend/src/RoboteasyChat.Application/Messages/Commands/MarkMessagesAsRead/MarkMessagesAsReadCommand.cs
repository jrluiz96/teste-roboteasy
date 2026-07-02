namespace RoboteasyChat.Application.Messages.Commands.MarkMessagesAsRead;

/// <summary>
/// Marks every unread message sent by <paramref name="SenderUserId"/> to
/// <paramref name="ReaderUserId"/> as read. The reader isn't taken from
/// <see cref="Common.Interfaces.ICurrentUserService"/> here because this command is
/// also invoked from <c>ChatHub</c>, where there's no HTTP request to resolve it from.
/// </summary>
public sealed record MarkMessagesAsReadCommand(Guid ReaderUserId, Guid SenderUserId) : IRequest<ResponseBase>;
