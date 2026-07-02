using System.Text.Json.Serialization;

namespace RoboteasyChat.Tests.Utils.Api.Dtos;

public sealed record LoginRequest(string? Login, string? Password);

public sealed record LoginResponse(
    [property: JsonPropertyName("expires_in")] int ExpiresIn,
    [property: JsonPropertyName("token_type")] string TokenType,
    [property: JsonPropertyName("access_token")] string AccessToken);
