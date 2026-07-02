namespace RoboteasyChat.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SecurityKey { get; set; } = string.Empty;

    public int ExpirationInSeconds { get; set; } = 86400;
}
