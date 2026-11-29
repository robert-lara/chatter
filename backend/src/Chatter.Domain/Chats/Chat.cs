namespace Chatter.Domain.Chats;

public sealed class Chat
{
    public const int MaximumTitleLength = 200;
    public const int MaximumUserMessageLength = 8000;

    private readonly List<Message> _messages = new();

    private Chat()
    {
        Title = string.Empty;
        UseHistory = true;
    }

    private Chat(string title, Guid createdByUserId, DateTime createdAtUtc)
    {
        Id = Guid.NewGuid();
        Title = title;
        CreatedByUserId = createdByUserId;
        CreatedAtUtc = createdAtUtc;
        UseHistory = true;
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public bool UseHistory { get; private set; }

    public IReadOnlyList<Message> Messages => _messages;

    public static Chat Create(string title, Guid createdByUserId, DateTime createdAtUtc)
    {
        return new Chat(RequireTitle(title), createdByUserId, createdAtUtc);
    }

    public void Rename(string title)
    {
        Title = RequireTitle(title);
    }

    public void ChangeHistoryUse(bool useHistory)
    {
        UseHistory = useHistory;
    }

    public Message AddMessage(MessageRole role, string content, DateTime createdAtUtc)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            throw new EmptyMessageContentException();
        }

        var message = new Message(Id, role, content, createdAtUtc);
        _messages.Add(message);
        return message;
    }

    private static string RequireTitle(string title)
    {
        var trimmedTitle = title.Trim();

        if (trimmedTitle.Length == 0)
        {
            throw new EmptyChatTitleException();
        }

        return trimmedTitle.Length <= MaximumTitleLength ? trimmedTitle : throw new ChatTitleTooLongException();
    }
}
