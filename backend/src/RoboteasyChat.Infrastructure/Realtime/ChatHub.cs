using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using RoboteasyChat.Application.Messages.Commands.MarkMessagesAsRead;

namespace RoboteasyChat.Infrastructure.Realtime;

[Authorize]
public sealed class ChatHub(IMediator mediator) : Hub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (!string.IsNullOrEmpty(userId))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }

        await base.OnConnectedAsync();
    }

    public async Task Typing(Guid recipientUserId)
    {
        var senderUserId = Context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (string.IsNullOrEmpty(senderUserId))
        {
            return;
        }

        await Clients.Group(recipientUserId.ToString()).SendAsync("UserTyping", senderUserId);
    }

    public async Task MarkAsRead(Guid senderUserId)
    {
        var readerUserIdClaim = Context.User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (!Guid.TryParse(readerUserIdClaim, out var readerUserId))
        {
            return;
        }

        await mediator.Send(new MarkMessagesAsReadCommand(readerUserId, senderUserId));
    }
}
