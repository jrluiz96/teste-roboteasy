using RoboteasyChat.Domain.Users;

namespace RoboteasyChat.Domain.UnitTests.Users;

public sealed class UserTests
{
    [Fact]
    public void Create_Should_Start_As_Not_Logged()
    {
        var user = User.Create("Bruno Garcia", "bruno", "hashed-password");

        user.Name.Should().Be("Bruno Garcia");
        user.Login.Should().Be("bruno");
        user.PasswordHash.Should().Be("hashed-password");
        user.Logged.Should().BeFalse();
    }

    [Fact]
    public void MarkAsLogged_Should_Set_Logged_To_True()
    {
        var user = User.Create("Bruno Garcia", "bruno", "hashed-password");

        user.MarkAsLogged();

        user.Logged.Should().BeTrue();
    }

    [Fact]
    public void MarkAsLoggedOut_Should_Set_Logged_To_False()
    {
        var user = User.Create("Bruno Garcia", "bruno", "hashed-password");
        user.MarkAsLogged();

        user.MarkAsLoggedOut();

        user.Logged.Should().BeFalse();
    }

    [Fact]
    public void SetPasswordHash_Should_Replace_Existing_Hash()
    {
        var user = User.Create("Bruno Garcia", "bruno", "old-hash");

        user.SetPasswordHash("new-hash");

        user.PasswordHash.Should().Be("new-hash");
    }
}
