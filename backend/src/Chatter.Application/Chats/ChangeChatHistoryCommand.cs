namespace Chatter.Application.Chats;

public sealed record ChangeChatHistoryCommand(Guid ChatId, bool UseHistory);
