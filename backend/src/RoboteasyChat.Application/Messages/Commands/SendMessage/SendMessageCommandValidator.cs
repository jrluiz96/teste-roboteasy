namespace RoboteasyChat.Application.Messages.Commands.SendMessage;

public sealed class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator()
    {
        RuleFor(x => x.RecipientUserId)
            .NotEmpty();

        RuleFor(x => x.Message)
            .NotEmpty().WithMessage("A mensagem não pode ser vazia.")
            .MaximumLength(4000);
    }
}
