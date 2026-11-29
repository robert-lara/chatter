namespace Chatter.Application.Flows;

public sealed record ConditionRequest(string Question, string Input, IReadOnlyList<string> Answers);
