namespace Chatter.Application.Chats;

public sealed record SendMessageCommand(Guid ChatId, string Content);
