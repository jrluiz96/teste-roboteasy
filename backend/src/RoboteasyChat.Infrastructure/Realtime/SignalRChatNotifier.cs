using Microsoft.AspNetCore.SignalR;
using RoboteasyChat.Application.Messages.Dtos;

namespace RoboteasyChat.Infrastructure.Realtime;

public sealed class SignalRChatNotifier(IHubContext<ChatHub> hubContext) : IChatNotifier
{
    public async Task NotifyMessageAsync(MessageDto message, CancellationToken cancellationToken = default)
    {
        var recipientGroup = message.RecipientUserId.ToString();
        var senderGroup = message.SenderUserId.ToString();

        await hubContext.Clients.Group(recipientGroup).SendAsync("ReceiveMessage", message, cancellationToken);
        await hubContext.Clients.Group(senderGroup).SendAsync("ReceiveMessage", message, cancellationToken);
    }

    public async Task NotifyUsersChangedAsync(CancellationToken cancellationToken = default)
    {
        await hubContext.Clients.All.SendAsync("UsersChanged", cancellationToken);
    }

    public async Task NotifyMessagesReadAsync(
        Guid readerUserId,
        Guid senderUserId,
        CancellationToken cancellationToken = default)
    {
        var payload = new MessagesReadDto(readerUserId, DateTime.UtcNow);
        await hubContext.Clients.Group(senderUserId.ToString()).SendAsync("MessagesRead", payload, cancellationToken);
    }
}
