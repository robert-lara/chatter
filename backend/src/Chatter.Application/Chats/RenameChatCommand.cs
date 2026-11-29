namespace Chatter.Application.Chats;

public sealed record RenameChatCommand(Guid ChatId, string Title);
