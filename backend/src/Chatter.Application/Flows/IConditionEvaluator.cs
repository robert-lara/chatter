using Chatter.Domain.Flows;

namespace Chatter.Application.Flows;

public interface IConditionEvaluator
{
    EvaluatorKind Kind { get; }

    Task<string> ChooseAnswerAsync(ConditionRequest request, CancellationToken cancellationToken);
}
