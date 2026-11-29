namespace Chatter.Application.Chats;

public sealed record SendMessageResult(MessageDto UserMessage, MessageDto ReplyMessage);
