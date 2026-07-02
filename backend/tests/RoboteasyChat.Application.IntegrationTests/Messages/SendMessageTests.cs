namespace RoboteasyChat.Application.IntegrationTests.Messages;

[Collection(nameof(ApiTestCollection))]
public sealed class SendMessageTests(RoboteasyChatApiFactory factory)
{
    private readonly IRoboteasyChatApiClient _api = factory.CreateApiClient();

    [Fact]
    public async Task Should_Return_Created_When_Message_Is_Valid()
    {
        var sender = await TestUserFactory.CreateAndLoginAsync(_api);
        var recipient = await TestUserFactory.CreateAndLoginAsync(_api);

        var response = await _api.SendMessageAsync(recipient.Id, new SendMessageRequest("Olá!"), sender.AccessToken);

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Content!.SenderUserId.Should().Be(sender.Id);
        response.Content.RecipientUserId.Should().Be(recipient.Id);
        response.Content.Content.Should().Be("Olá!");
    }

    [Fact]
    public async Task Should_Return_Unprocessable_When_Message_Is_Empty()
    {
        var sender = await TestUserFactory.CreateAndLoginAsync(_api);
        var recipient = await TestUserFactory.CreateAndLoginAsync(_api);

        var response = await _api.SendMessageAsync(
            recipient.Id, new SendMessageRequest(string.Empty), sender.AccessToken);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Should_Return_Unprocessable_When_Sending_To_Self()
    {
        var sender = await TestUserFactory.CreateAndLoginAsync(_api);

        var response = await _api.SendMessageAsync(sender.Id, new SendMessageRequest("Olá!"), sender.AccessToken);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Should_Return_Unprocessable_When_Recipient_Does_Not_Exist()
    {
        var sender = await TestUserFactory.CreateAndLoginAsync(_api);

        var response = await _api.SendMessageAsync(Guid.NewGuid(), new SendMessageRequest("Olá!"), sender.AccessToken);

        response.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Should_Return_Unauthorized_Without_Token()
    {
        var recipient = await TestUserFactory.CreateAndLoginAsync(_api);

        var response = await _api.SendMessageAsync(recipient.Id, new SendMessageRequest("Olá!"), string.Empty);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
