using Chatter.Application.Flows;
using Chatter.Domain.Flows;

namespace Chatter.Infrastructure.Prompts;

public sealed class MockConditionEvaluator : IConditionEvaluator
{
    public MockConditionEvaluator(EvaluatorKind kind)
    {
        Kind = kind;
    }

    public EvaluatorKind Kind { get; }

    public Task<string> ChooseAnswerAsync(ConditionRequest request, CancellationToken cancellationToken)
    {
        var mentioned = request.Answers.FirstOrDefault(answer =>
            request.Input.Contains(answer, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(mentioned ?? request.Answers[0]);
    }
}
