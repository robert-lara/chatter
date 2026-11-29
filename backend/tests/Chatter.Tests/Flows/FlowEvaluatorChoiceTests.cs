using Chatter.Application.Flows;
using Chatter.Domain.Flows;

namespace Chatter.Tests.Flows;

public sealed class FlowEvaluatorChoiceTests
{
    private readonly StubConditionEvaluator _anthropic = new("left", EvaluatorKind.Anthropic);
    private readonly StubConditionEvaluator _jev = new("left", EvaluatorKind.Jev);

    [Fact]
    public async Task RunAsync_ConditionSetToJev_AsksOnlyJev()
    {
        var runner = new FlowRunner(new RecordingPromptRunner(), [_anthropic, _jev]);

        await runner.RunAsync(BuildFlow(EvaluatorKind.Jev), "hello", [], CancellationToken.None);

        Assert.Empty(_anthropic.Requests);
        Assert.Single(_jev.Requests);
    }

    [Fact]
    public async Task RunAsync_ConditionSetToAnthropic_AsksOnlyAnthropic()
    {
        var runner = new FlowRunner(new RecordingPromptRunner(), [_anthropic, _jev]);

        await runner.RunAsync(BuildFlow(EvaluatorKind.Anthropic), "hello", [], CancellationToken.None);

        Assert.Single(_anthropic.Requests);
        Assert.Empty(_jev.Requests);
    }

    [Fact]
    public void Create_ConditionWithoutChosenEvaluator_DefaultsToAnthropic()
    {
        var condition = FlowNode.CreateCondition("Which way?", ["left", "right"]);

        Assert.Equal(EvaluatorKind.Anthropic, condition.Evaluator);
    }

    private static Flow BuildFlow(EvaluatorKind evaluator)
    {
        var input = FlowNode.CreateInput();
        var output = FlowNode.CreateOutput();
        var condition = FlowNode.Create(
            Guid.NewGuid(),
            NodeKind.Condition,
            "Which way?",
            0,
            0,
            ["left", "right"],
            evaluator);

        return Flow.Create(
            Guid.NewGuid(),
            [input, condition, output],
            [
                FlowEdge.Connect(input, condition),
                FlowEdge.Connect(condition, "left", output),
                FlowEdge.Connect(condition, "right", output),
            ]);
    }
}
