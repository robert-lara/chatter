using Chatter.Domain.Flows;

namespace Chatter.Api.Contracts;

public sealed record SaveFlowNodeRequest(
    Guid Id,
    NodeKind Kind,
    string? PromptText,
    double X,
    double Y,
    IReadOnlyList<string>? Answers,
    EvaluatorKind Evaluator);
