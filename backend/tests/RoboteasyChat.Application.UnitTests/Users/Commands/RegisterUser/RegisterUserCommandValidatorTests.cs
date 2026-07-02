using RoboteasyChat.Application.Users.Commands.RegisterUser;

namespace RoboteasyChat.Application.UnitTests.Users.Commands.RegisterUser;

public sealed class RegisterUserCommandValidatorTests
{
    private readonly RegisterUserCommandValidator _validator = new();

    [Fact]
    public void Should_Pass_When_Command_Is_Valid()
    {
        var command = new RegisterUserCommand("Bruno Garcia", "bruno", "1234", false);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData(null, "login", "1234")]
    [InlineData("", "login", "1234")]
    [InlineData("name", null, "1234")]
    [InlineData("name", "", "1234")]
    [InlineData("name", "login", null)]
    [InlineData("name", "login", "")]
    public void Should_Fail_When_Required_Fields_Are_Null_Or_Empty(string? name, string? login, string? password)
    {
        var command = new RegisterUserCommand(name, login, password, false);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }

    [Fact]
    public void Should_Fail_When_Password_Is_Too_Short()
    {
        var command = new RegisterUserCommand("name", "login", "123", false);

        var result = _validator.Validate(command);

        result.IsValid.Should().BeFalse();
    }
}
