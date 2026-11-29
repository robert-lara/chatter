using Chatter.Domain.Flows;

namespace Chatter.Application.Flows;

public sealed record FlowNodeDto(
    Guid Id,
    NodeKind Kind,
    string PromptText,
    double X,
    double Y,
    IReadOnlyList<string> Answers,
    EvaluatorKind Evaluator);
