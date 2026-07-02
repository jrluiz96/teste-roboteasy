using RoboteasyChat.Application.Messages.Commands.SendMessage;

namespace RoboteasyChat.Application.UnitTests.Messages.Commands.SendMessage;

public sealed class SendMessageCommandValidatorTests
{
    private readonly SendMessageCommandValidator _validator = new();

    [Fact]
    public void Should_Pass_When_Command_Is_Valid()
    {
        var command = new SendMessageCommand(Guid.NewGuid(), "Olá!");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_Fail_When_Message_Is_Empty()
    {
        var command = new SendMessageCommand(Guid.NewGuid(), string.Empty);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Fail_When_Recipient_Is_Empty()
    {
        var command = new SendMessageCommand(Guid.Empty, "Olá!");

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
