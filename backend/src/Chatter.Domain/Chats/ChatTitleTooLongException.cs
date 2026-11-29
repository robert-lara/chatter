namespace Chatter.Domain.Chats;

public sealed class ChatTitleTooLongException : Exception
{
    public ChatTitleTooLongException()
        : base($"The chat title must not be longer than {Chat.MaximumTitleLength} characters.")
    {
    }
}
