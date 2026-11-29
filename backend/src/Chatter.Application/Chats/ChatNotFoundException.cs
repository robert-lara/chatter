namespace Chatter.Application.Chats;

public sealed class ChatNotFoundException : Exception
{
    public ChatNotFoundException(Guid chatId)
        : base($"The chat {chatId} does not exist.")
    {
    }
}
