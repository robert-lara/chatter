namespace Chatter.Api.Contracts;

public sealed record FlowNodeResponse(
    Guid Id,
    string Kind,
    string PromptText,
    double X,
    double Y,
    IReadOnlyList<string> Answers,
    string Evaluator);
