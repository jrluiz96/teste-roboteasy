namespace RoboteasyChat.Application.IntegrationTests.Messages;

[Collection(nameof(ApiTestCollection))]
public sealed class GetConversationTests(RoboteasyChatApiFactory factory)
{
    private readonly IRoboteasyChatApiClient _api = factory.CreateApiClient();

    [Fact]
    public async Task Should_Return_Messages_From_Both_Directions_In_Order()
    {
        var userA = await TestUserFactory.CreateAndLoginAsync(_api);
        var userB = await TestUserFactory.CreateAndLoginAsync(_api);

        await _api.SendMessageAsync(userB.Id, new SendMessageRequest("Oi B!"), userA.AccessToken);
        await _api.SendMessageAsync(userA.Id, new SendMessageRequest("Oi A!"), userB.AccessToken);

        var response = await _api.GetConversationAsync(userB.Id, userA.AccessToken);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content!.Should().HaveCount(2);
        response.Content!.Select(m => m.Content).Should().ContainInOrder("Oi B!", "Oi A!");
    }

    [Fact]
    public async Task Should_Mark_Incoming_Messages_As_Read_When_Conversation_Is_Opened()
    {
        var userA = await TestUserFactory.CreateAndLoginAsync(_api);
        var userB = await TestUserFactory.CreateAndLoginAsync(_api);

        await _api.SendMessageAsync(userB.Id, new SendMessageRequest("Oi B!"), userA.AccessToken);

        var beforeReading = await _api.ListUsersAsync(userB.AccessToken);
        beforeReading.Content!.Should().Contain(u => u.Id == userA.Id && u.HasUnreadMessages);

        await _api.GetConversationAsync(userA.Id, userB.AccessToken);

        var afterReading = await _api.ListUsersAsync(userB.AccessToken);
        afterReading.Content!.Should().Contain(u => u.Id == userA.Id && !u.HasUnreadMessages);
    }

    [Fact]
    public async Task Should_Expose_ReadAt_On_Messages_Once_Read()
    {
        var userA = await TestUserFactory.CreateAndLoginAsync(_api);
        var userB = await TestUserFactory.CreateAndLoginAsync(_api);

        var sent = await _api.SendMessageAsync(userB.Id, new SendMessageRequest("Oi B!"), userA.AccessToken);
        sent.Content!.ReadAt.Should().BeNull();

        await _api.GetConversationAsync(userA.Id, userB.AccessToken);

        var conversation = await _api.GetConversationAsync(userB.Id, userA.AccessToken);
        conversation.Content!.Single(m => m.Id == sent.Content.Id).ReadAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Should_Return_Unauthorized_Without_Token()
    {
        var userB = await TestUserFactory.CreateAndLoginAsync(_api);

        var response = await _api.GetConversationAsync(userB.Id, string.Empty);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
