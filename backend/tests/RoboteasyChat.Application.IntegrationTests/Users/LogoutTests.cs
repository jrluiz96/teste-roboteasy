namespace RoboteasyChat.Application.IntegrationTests.Users;

[Collection(nameof(ApiTestCollection))]
public sealed class LogoutTests(RoboteasyChatApiFactory factory)
{
    private readonly IRoboteasyChatApiClient _api = factory.CreateApiClient();

    [Fact]
    public async Task Should_Return_Ok_When_Authenticated()
    {
        var user = await TestUserFactory.CreateAndLoginAsync(_api);

        var response = await _api.LogoutAsync(user.AccessToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Should_Mark_User_As_Logged_Out()
    {
        var user = await TestUserFactory.CreateAndLoginAsync(_api);
        await _api.LogoutAsync(user.AccessToken);

        var otherUser = await TestUserFactory.CreateAndLoginAsync(_api);
        var users = await _api.ListUsersAsync(otherUser.AccessToken);

        users.Content!.Should().Contain(u => u.Id == user.Id && !u.Logged);
    }

    [Fact]
    public async Task Should_Return_Unauthorized_Without_Token()
    {
        var response = await _api.LogoutAsync(string.Empty);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
