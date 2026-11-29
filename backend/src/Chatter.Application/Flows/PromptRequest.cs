namespace Chatter.Application.Flows;

public sealed record PromptRequest(string Instructions, string Input, IReadOnlyList<ConversationTurn> History);
