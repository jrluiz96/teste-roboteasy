using System.Text.Json.Serialization;

namespace RoboteasyChat.Application.Users.Dtos;

public sealed record LoginResultDto(
    [property: JsonPropertyName("expires_in")] int ExpiresIn,
    [property: JsonPropertyName("token_type")] string TokenType,
    [property: JsonPropertyName("access_token")] string AccessToken);
