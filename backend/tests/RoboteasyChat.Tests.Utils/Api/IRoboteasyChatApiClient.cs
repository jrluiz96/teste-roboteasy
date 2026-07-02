using Refit;
using RoboteasyChat.Tests.Utils.Api.Dtos;

namespace RoboteasyChat.Tests.Utils.Api;

public interface IRoboteasyChatApiClient
{
    [Post("/api/users")]
    Task<ApiResponse<UserResponse>> RegisterAsync([Body] RegisterUserRequest request);

    [Post("/api/login")]
    Task<ApiResponse<LoginResponse>> LoginAsync([Body] LoginRequest request);

    [Post("/api/logout")]
    Task<IApiResponse> LogoutAsync([Authorize("Bearer")] string accessToken);

    [Get("/api/users")]
    Task<ApiResponse<List<UserResponse>>> ListUsersAsync([Authorize("Bearer")] string accessToken);

    [Post("/api/users/message/{recipientUserId}")]
    Task<ApiResponse<MessageResponse>> SendMessageAsync(
        Guid recipientUserId,
        [Body] SendMessageRequest request,
        [Authorize("Bearer")] string accessToken);

    [Get("/api/users/message/{recipientUserId}")]
    Task<ApiResponse<List<MessageResponse>>> GetConversationAsync(
        Guid recipientUserId,
        [Authorize("Bearer")] string accessToken);
}
