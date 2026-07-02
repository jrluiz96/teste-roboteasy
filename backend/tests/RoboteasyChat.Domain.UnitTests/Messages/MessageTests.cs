using RoboteasyChat.Domain.Messages;

namespace RoboteasyChat.Domain.UnitTests.Messages;

public sealed class MessageTests
{
    [Fact]
    public void Create_Should_Start_As_Unread()
    {
        var senderId = Guid.NewGuid();
        var recipientId = Guid.NewGuid();

        var message = Message.Create(senderId, recipientId, "Olá!");

        message.SenderUserId.Should().Be(senderId);
        message.RecipientUserId.Should().Be(recipientId);
        message.Content.Should().Be("Olá!");
        message.ReadAt.Should().BeNull();
    }

    [Fact]
    public void MarkAsRead_Should_Set_ReadAt()
    {
        var message = Message.Create(Guid.NewGuid(), Guid.NewGuid(), "Olá!");

        message.MarkAsRead();

        message.ReadAt.Should().NotBeNull();
    }

    [Fact]
    public void MarkAsRead_Should_Be_Idempotent()
    {
        var message = Message.Create(Guid.NewGuid(), Guid.NewGuid(), "Olá!");

        message.MarkAsRead();
        var firstReadAt = message.ReadAt;
        message.MarkAsRead();

        message.ReadAt.Should().Be(firstReadAt);
    }
}
