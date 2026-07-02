namespace RoboteasyChat.Application.Messages.Queries.GetConversation;

public sealed record GetConversationQuery(Guid RecipientUserId) : IRequest<ResponseBase>;
