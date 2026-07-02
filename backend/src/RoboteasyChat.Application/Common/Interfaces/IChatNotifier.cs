using RoboteasyChat.Application.Messages.Dtos;

namespace RoboteasyChat.Application.Common.Interfaces;

public interface IChatNotifier
{
    Task NotifyMessageAsync(MessageDto message, CancellationToken cancellationToken = default);

    Task NotifyUsersChangedAsync(CancellationToken cancellationToken = default);

    Task NotifyMessagesReadAsync(Guid readerUserId, Guid senderUserId, CancellationToken cancellationToken = default);
}
