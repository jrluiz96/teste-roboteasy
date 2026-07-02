namespace RoboteasyChat.Domain.Messages;

public sealed class Message : EntityBase
{
    public Guid SenderUserId { get; private set; }
    public Guid RecipientUserId { get; private set; }
    public string Content { get; private set; } = string.Empty;
    public DateTime? ReadAt { get; private set; }

    public User? SenderUser { get; private set; }
    public User? RecipientUser { get; private set; }

    private Message()
    {
    }

    public static Message Create(Guid senderUserId, Guid recipientUserId, string content)
    {
        return new Message
        {
            SenderUserId = senderUserId,
            RecipientUserId = recipientUserId,
            Content = content,
        };
    }

    public void MarkAsRead() => ReadAt ??= DateTime.UtcNow;
}
