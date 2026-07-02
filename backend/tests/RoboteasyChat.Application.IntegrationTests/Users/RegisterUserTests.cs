namespace RoboteasyChat.Application.IntegrationTests.Users;

[Collection(nameof(ApiTestCollection))]
public sealed class RegisterUserTests(RoboteasyChatApiFactory factory)
{
    private readonly IRoboteasyChatApiClient _api = factory.CreateApiClient();

    [Fact]
    public async Task Should_Return_Created_When_Data_Is_Valid()
    {
        var login = $"user{Guid.NewGuid():N}"[..20];

        var response = await _api.RegisterAsync(new RegisterUserRequest("Bruno Garcia", login, "1234", false));

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content!.Login.Should().Be(login);
        response.Content.Logged.Should().BeFalse();
    }

    [Fact]
    public async Task Should_Return_Unprocessable_When_Login_Already_Exists()
    {
        var login = $"user{Guid.NewGuid():N}"[..20];
        await _api.RegisterAsync(new RegisterUserRequest("Bruno Garcia", login, "1234", false));

        var response = await _api.RegisterAsync(new RegisterUserRequest("Outro Nome", login, "1234", false));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Theory]
    [InlineData(null, "login", "1234")]
    [InlineData("", "login", "1234")]
    [InlineData("name", null, "1234")]
    [InlineData("name", "login", null)]
    [InlineData("name", "login", "")]
    public async Task Should_Return_Unprocessable_When_Required_Fields_Are_Null_Or_Empty(
        string? name, string? login, string? password)
    {
        var response = await _api.RegisterAsync(new RegisterUserRequest(name, login, password, false));

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }
}
