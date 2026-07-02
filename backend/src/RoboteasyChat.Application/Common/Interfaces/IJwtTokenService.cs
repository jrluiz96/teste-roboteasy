using RoboteasyChat.Domain.Users;

namespace RoboteasyChat.Application.Common.Interfaces;

public interface IJwtTokenService
{
    JwtToken GenerateToken(User user);
}

public sealed record JwtToken(string AccessToken, int ExpiresInSeconds);
