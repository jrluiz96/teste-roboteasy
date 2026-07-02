namespace RoboteasyChat.Domain.Users;

public sealed class User : EntityBase
{
    public string Name { get; private set; } = string.Empty;
    public string Login { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool Logged { get; private set; }

    private User()
    {
    }

    public static User Create(string name, string login, string passwordHash)
    {
        return new User
        {
            Name = name,
            Login = login,
            PasswordHash = passwordHash,
            Logged = false,
        };
    }

    public void SetPasswordHash(string passwordHash) => PasswordHash = passwordHash;

    public void MarkAsLogged() => Logged = true;

    public void MarkAsLoggedOut() => Logged = false;
}
