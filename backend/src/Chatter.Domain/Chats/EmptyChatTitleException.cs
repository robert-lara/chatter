namespace Chatter.Domain.Chats;

public sealed class EmptyChatTitleException : Exception
{
    public EmptyChatTitleException()
        : base("The chat title must not be empty.")
    {
    }
}
