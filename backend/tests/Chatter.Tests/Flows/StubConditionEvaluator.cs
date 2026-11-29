using Chatter.Application.Flows;
using Chatter.Domain.Flows;

namespace Chatter.Tests.Flows;

public sealed class StubConditionEvaluator : IConditionEvaluator
{
    private readonly string _answer;
    private readonly EvaluatorKind _kind;
    private readonly List<ConditionRequest> _requests = new();

    public StubConditionEvaluator(string answer, EvaluatorKind kind = EvaluatorKind.Anthropic)
    {
        _answer = answer;
        _kind = kind;
    }

    public EvaluatorKind Kind => _kind;

    public IReadOnlyList<ConditionRequest> Requests => _requests;

    public Task<string> ChooseAnswerAsync(ConditionRequest request, CancellationToken cancellationToken)
    {
        _requests.Add(request);
        return Task.FromResult(_answer);
    }
}
