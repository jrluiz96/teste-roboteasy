namespace RoboteasyChat.Application.IntegrationTests.Users;

[Collection(nameof(ApiTestCollection))]
public sealed class LoginTests(RoboteasyChatApiFactory factory)
{
    private readonly IRoboteasyChatApiClient _api = factory.CreateApiClient();

    [Fact]
    public async Task Should_Return_Token_When_Credentials_Are_Valid()
    {
        var login = $"user{Guid.NewGuid():N}"[..20];
        await _api.RegisterAsync(new RegisterUserRequest("Bruno Garcia", login, "1234", false));

        var response = await _api.LoginAsync(new LoginRequest(login, "1234"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content!.TokenType.Should().Be("Bearer");
        response.Content.AccessToken.Should().NotBeNullOrWhiteSpace();
        response.Content.ExpiresIn.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Should_Mark_User_As_Logged_After_Login()
    {
        var user = await TestUserFactory.CreateAndLoginAsync(_api);

        var users = await _api.ListUsersAsync(user.AccessToken);
        var otherUser = await TestUserFactory.CreateAndLoginAsync(_api);
        var usersFromOtherPerspective = await _api.ListUsersAsync(otherUser.AccessToken);

        usersFromOtherPerspective.Content!.Should().Contain(u => u.Id == user.Id && u.Logged);
    }

    [Fact]
    public async Task Should_Return_Unauthorized_When_Password_Is_Wrong()
    {
        var login = $"user{Guid.NewGuid():N}"[..20];
        await _api.RegisterAsync(new RegisterUserRequest("Bruno Garcia", login, "1234", false));

        var response = await _api.LoginAsync(new LoginRequest(login, "wrong-password"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Should_Return_Unauthorized_When_User_Does_Not_Exist()
    {
        var response = await _api.LoginAsync(new LoginRequest($"unknown{Guid.NewGuid():N}", "1234"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
