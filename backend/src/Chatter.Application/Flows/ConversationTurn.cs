using Chatter.Domain.Chats;

namespace Chatter.Application.Flows;

public sealed record ConversationTurn(MessageRole Role, string Content);
