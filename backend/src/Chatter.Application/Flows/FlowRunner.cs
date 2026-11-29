using Chatter.Domain.Flows;

namespace Chatter.Application.Flows;

public sealed class FlowRunner
{
    private const string PromptSeparator = "\n";
    private static readonly TimeSpan DefaultRunTimeout = TimeSpan.FromSeconds(120);

    private readonly IPromptRunner _promptRunner;
    private readonly IReadOnlyList<IConditionEvaluator> _conditionEvaluators;
    private readonly TimeSpan _runTimeout;

    public FlowRunner(
        IPromptRunner promptRunner,
        IEnumerable<IConditionEvaluator> conditionEvaluators,
        TimeSpan? runTimeout = null)
    {
        _promptRunner = promptRunner;
        _conditionEvaluators = conditionEvaluators.ToList();
        _runTimeout = runTimeout ?? DefaultRunTimeout;
    }

    public async Task<string> RunAsync(
        Flow flow,
        string userMessage,
        IReadOnlyList<ConversationTurn> history,
        CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(_runTimeout);

        try
        {
            return await WalkAsync(flow, userMessage, history, timeout.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new FlowRunTimedOutException();
        }
    }

    private async Task<string> WalkAsync(
        Flow flow,
        string userMessage,
        IReadOnlyList<ConversationTurn> history,
        CancellationToken cancellationToken)
    {
        var text = userMessage;
        var node = flow.InputNode;

        while (node.Kind != NodeKind.Output)
        {
            string? answer = null;

            if (node.Kind == NodeKind.Condition)
            {
                answer = await ChooseAnswerAsync(node, text, cancellationToken);
            }
            else
            {
                text = await ApplyNodeAsync(node, text, history, cancellationToken);
            }

            node = flow.NextNode(node, answer);
        }

        return text;
    }

    private async Task<string> ChooseAnswerAsync(FlowNode node, string text, CancellationToken cancellationToken)
    {
        var request = new ConditionRequest(node.PromptText, text, node.Answers);
        var evaluator = _conditionEvaluators.Single(candidate => candidate.Kind == node.Evaluator);
        var answer = await evaluator.ChooseAnswerAsync(request, cancellationToken);

        return node.Answers.Contains(answer) ? answer : throw new UnknownConditionAnswerException(answer);
    }

    private async Task<string> ApplyNodeAsync(
        FlowNode node,
        string text,
        IReadOnlyList<ConversationTurn> history,
        CancellationToken cancellationToken)
    {
        switch (node.Kind)
        {
            case NodeKind.Input:
                return text;
            case NodeKind.AddPrompt:
                return node.PromptText + PromptSeparator + text;
            case NodeKind.RunPrompt:
                return await _promptRunner.RunAsync(new PromptRequest(node.PromptText, text, history), cancellationToken);
            default:
                throw new ArgumentOutOfRangeException(nameof(node), node.Kind, "Unsupported node kind.");
        }
    }
}
