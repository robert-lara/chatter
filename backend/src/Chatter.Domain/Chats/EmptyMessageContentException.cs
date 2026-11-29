namespace Chatter.Domain.Chats;

public sealed class EmptyMessageContentException : Exception
{
    public EmptyMessageContentException()
        : base("The message content must not be empty.")
    {
    }
}
