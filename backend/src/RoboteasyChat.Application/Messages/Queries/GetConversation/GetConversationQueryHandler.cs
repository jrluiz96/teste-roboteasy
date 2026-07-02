using RoboteasyChat.Application.Messages.Dtos;

namespace RoboteasyChat.Application.Messages.Queries.GetConversation;

public sealed class GetConversationQueryHandler(IChatDbContext context, ICurrentUserService currentUserService)
    : IRequestHandler<GetConversationQuery, ResponseBase>
{
    public async Task<ResponseBase> Handle(GetConversationQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = currentUserService.UserId!.Value;

        var unreadMessages = await context.Messages
            .Where(m =>
                m.SenderUserId == request.RecipientUserId &&
                m.RecipientUserId == currentUserId &&
                m.ReadAt == null)
            .ToListAsync(cancellationToken);

        if (unreadMessages.Count != 0)
        {
            foreach (var message in unreadMessages)
            {
                message.MarkAsRead();
            }

            await context.SaveChangesAsync(cancellationToken);
        }

        var messages = await context.Messages
            .AsNoTracking()
            .Where(m =>
                (m.SenderUserId == currentUserId && m.RecipientUserId == request.RecipientUserId) ||
                (m.SenderUserId == request.RecipientUserId && m.RecipientUserId == currentUserId))
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDto(m.Id, m.SenderUserId, m.RecipientUserId, m.Content, m.CreatedAt))
            .ToListAsync(cancellationToken);

        return new OkResponse<IReadOnlyCollection<MessageDto>>(messages);
    }
}
