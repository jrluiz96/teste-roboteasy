using RoboteasyChat.Application.Messages.Dtos;

namespace RoboteasyChat.Application.Common.Interfaces;

public interface IChatNotifier
{
    Task NotifyMessageAsync(MessageDto message, CancellationToken cancellationToken = default);

    Task NotifyUsersChangedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Tells <paramref name="senderUserId"/> that <paramref name="readerUserId"/> has just
    /// read the messages sent to them, so the sender's UI can flip the checkmarks live.
    /// </summary>
    Task NotifyMessagesReadAsync(Guid readerUserId, Guid senderUserId, CancellationToken cancellationToken = default);
}
