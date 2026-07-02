namespace RoboteasyChat.Application.Messages.Commands.SendMessage;

public sealed record SendMessageCommand(Guid RecipientUserId, string? Message) : IRequest<ResponseBase>;
