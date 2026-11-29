namespace Chatter.Domain.Chats;

public sealed class Message
{
    private Message()
    {
        Content = string.Empty;
    }

    internal Message(Guid chatId, MessageRole role, string content, DateTime createdAtUtc)
    {
        Id = Guid.NewGuid();
        ChatId = chatId;
        Role = role;
        Content = content;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }

    public Guid ChatId { get; private set; }

    public MessageRole Role { get; private set; }

    public string Content { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
}
