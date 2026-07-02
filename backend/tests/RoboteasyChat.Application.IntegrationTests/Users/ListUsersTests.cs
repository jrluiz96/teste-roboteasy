namespace RoboteasyChat.Application.IntegrationTests.Users;

[Collection(nameof(ApiTestCollection))]
public sealed class ListUsersTests(RoboteasyChatApiFactory factory)
{
    private readonly IRoboteasyChatApiClient _api = factory.CreateApiClient();

    [Fact]
    public async Task Should_Not_Include_The_Requesting_User()
    {
        var user = await TestUserFactory.CreateAndLoginAsync(_api);

        var response = await _api.ListUsersAsync(user.AccessToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content!.Should().NotContain(u => u.Id == user.Id);
    }

    [Fact]
    public async Task Should_Include_Other_Users()
    {
        var userA = await TestUserFactory.CreateAndLoginAsync(_api);
        var userB = await TestUserFactory.CreateAndLoginAsync(_api);

        var response = await _api.ListUsersAsync(userA.AccessToken);

        response.Content!.Should().Contain(u => u.Id == userB.Id);
    }

    [Fact]
    public async Task Should_Return_Unauthorized_Without_Token()
    {
        var response = await _api.ListUsersAsync(string.Empty);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
