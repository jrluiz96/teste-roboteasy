using RoboteasyChat.Application.Messages.Dtos;
using RoboteasyChat.Domain.Messages;

namespace RoboteasyChat.Application.Messages.Commands.SendMessage;

public sealed class SendMessageCommandHandler(
    IChatDbContext context,
    IChatNotifier notifier,
    ICurrentUserService currentUserService)
    : IRequestHandler<SendMessageCommand, ResponseBase>
{
    public async Task<ResponseBase> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var senderUserId = currentUserService.UserId!.Value;

        if (senderUserId == request.RecipientUserId)
        {
            return new UnprocessableResponse(["Não é possível enviar uma mensagem para si mesmo."]);
        }

        var existingUsersCount = await context.Users
            .CountAsync(u => u.Id == senderUserId || u.Id == request.RecipientUserId, cancellationToken);

        if (existingUsersCount < 2)
        {
            return new UnprocessableResponse(["Usuário remetente ou destinatário não encontrado."]);
        }

        var message = Message.Create(senderUserId, request.RecipientUserId, request.Message!);

        context.Messages.Add(message);
        await context.SaveChangesAsync(cancellationToken);

        var dto = new MessageDto(
            message.Id,
            message.SenderUserId,
            message.RecipientUserId,
            message.Content,
            message.CreatedAt,
            message.ReadAt);

        await notifier.NotifyMessageAsync(dto, cancellationToken);

        return new CreatedResponse<MessageDto>(dto);
    }
}
