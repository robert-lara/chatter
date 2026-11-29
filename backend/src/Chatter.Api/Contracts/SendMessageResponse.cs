namespace Chatter.Api.Contracts;

public sealed record SendMessageResponse(MessageResponse UserMessage, MessageResponse ReplyMessage);
