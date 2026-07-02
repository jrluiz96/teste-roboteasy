using RoboteasyChat.Tests.Utils.Api;
using RoboteasyChat.Tests.Utils.Api.Dtos;

namespace RoboteasyChat.Tests.Utils;

public static class TestUserFactory
{
    public const string DefaultPassword = "1234";

    public static async Task<TestUser> CreateAndLoginAsync(
        IRoboteasyChatApiClient api,
        string? name = null,
        string password = DefaultPassword)
    {
        var login = $"user{Guid.NewGuid():N}"[..20];
        name ??= $"Test {login}";

        var registerResponse = await api.RegisterAsync(new RegisterUserRequest(name, login, password, false));
        if (!registerResponse.IsSuccessStatusCode || registerResponse.Content is null)
        {
            throw new InvalidOperationException($"Failed to register test user: {registerResponse.StatusCode}");
        }

        var loginResponse = await api.LoginAsync(new LoginRequest(login, password));
        if (!loginResponse.IsSuccessStatusCode || loginResponse.Content is null)
        {
            throw new InvalidOperationException($"Failed to login test user: {loginResponse.StatusCode}");
        }

        return new TestUser(registerResponse.Content.Id, login, name, loginResponse.Content.AccessToken);
    }
}

public sealed record TestUser(Guid Id, string Login, string Name, string AccessToken);
