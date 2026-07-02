using RoboteasyChat.Application.Messages.Commands.MarkMessagesAsRead;
using RoboteasyChat.Application.Messages.Dtos;

namespace RoboteasyChat.Application.Messages.Queries.GetConversation;

public sealed class GetConversationQueryHandler(
    IChatDbContext context,
    ICurrentUserService currentUserService,
    IMediator mediator)
    : IRequestHandler<GetConversationQuery, ResponseBase>
{
    public async Task<ResponseBase> Handle(GetConversationQuery request, CancellationToken cancellationToken)
    {
        var currentUserId = currentUserService.UserId!.Value;

        await mediator.Send(new MarkMessagesAsReadCommand(currentUserId, request.RecipientUserId), cancellationToken);

        var messages = await context.Messages
            .AsNoTracking()
            .Where(m =>
                (m.SenderUserId == currentUserId && m.RecipientUserId == request.RecipientUserId) ||
                (m.SenderUserId == request.RecipientUserId && m.RecipientUserId == currentUserId))
            .OrderBy(m => m.CreatedAt)
            .Select(m => new MessageDto(m.Id, m.SenderUserId, m.RecipientUserId, m.Content, m.CreatedAt, m.ReadAt))
            .ToListAsync(cancellationToken);

        return new OkResponse<IReadOnlyCollection<MessageDto>>(messages);
    }
}
