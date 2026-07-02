namespace RoboteasyChat.Application.Messages.Commands.MarkMessagesAsRead;

public sealed class MarkMessagesAsReadCommandHandler(IChatDbContext context, IChatNotifier notifier)
    : IRequestHandler<MarkMessagesAsReadCommand, ResponseBase>
{
    public async Task<ResponseBase> Handle(MarkMessagesAsReadCommand request, CancellationToken cancellationToken)
    {
        var unreadMessages = await context.Messages
            .Where(m =>
                m.SenderUserId == request.SenderUserId &&
                m.RecipientUserId == request.ReaderUserId &&
                m.ReadAt == null)
            .ToListAsync(cancellationToken);

        if (unreadMessages.Count == 0)
        {
            return new NoContentResponse();
        }

        foreach (var message in unreadMessages)
        {
            message.MarkAsRead();
        }

        await context.SaveChangesAsync(cancellationToken);

        await notifier.NotifyMessagesReadAsync(request.ReaderUserId, request.SenderUserId, cancellationToken);

        return new NoContentResponse();
    }
}
