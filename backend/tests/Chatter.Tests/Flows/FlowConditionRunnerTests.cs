using Chatter.Application.Flows;
using Chatter.Domain.Flows;
using Chatter.Infrastructure.Prompts;

namespace Chatter.Tests.Flows;

public sealed class FlowConditionRunnerTests
{
    private readonly FlowNode _input = FlowNode.CreateInput();
    private readonly FlowNode _output = FlowNode.CreateOutput();
    private readonly FlowNode _condition = FlowNode.CreateCondition("Which mood?", ["happy", "sad"]);
    private readonly FlowNode _happyPrompt = FlowNode.CreateAddPrompt("Celebrate:");
    private readonly FlowNode _sadPrompt = FlowNode.CreateAddPrompt("Comfort:");

    [Theory]
    [InlineData("I feel happy today", "Celebrate:\nI feel happy today")]
    [InlineData("so sad", "Comfort:\nso sad")]
    public async Task RunAsync_Condition_RoutesToTheBranchOfTheChosenAnswer(string message, string expected)
    {
        var runner = new FlowRunner(new RecordingPromptRunner(), [new MockConditionEvaluator(EvaluatorKind.Anthropic)]);

        var output = await runner.RunAsync(BuildFlow(), message, [], CancellationToken.None);

        Assert.Equal(expected, output);
    }

    [Fact]
    public async Task RunAsync_Condition_PassesQuestionTextAndAnswersToTheEvaluator()
    {
        var evaluator = new StubConditionEvaluator("sad");
        var runner = new FlowRunner(new RecordingPromptRunner(), [evaluator]);

        await runner.RunAsync(BuildFlow(), "hello", [], CancellationToken.None);

        var request = Assert.Single(evaluator.Requests);
        Assert.Equal("Which mood?", request.Question);
        Assert.Equal("hello", request.Input);
        Assert.Equal(new[] { "happy", "sad" }, request.Answers);
    }

    [Fact]
    public async Task RunAsync_EvaluatorChoosesUnknownAnswer_ThrowsUnknownConditionAnswerException()
    {
        var runner = new FlowRunner(new RecordingPromptRunner(), [new StubConditionEvaluator("angry")]);

        await Assert.ThrowsAsync<UnknownConditionAnswerException>(
            () => runner.RunAsync(BuildFlow(), "hello", [], CancellationToken.None));
    }

    private Flow BuildFlow()
    {
        return Flow.Create(
            Guid.NewGuid(),
            [_input, _condition, _happyPrompt, _sadPrompt, _output],
            [
                FlowEdge.Connect(_input, _condition),
                FlowEdge.Connect(_condition, "happy", _happyPrompt),
                FlowEdge.Connect(_condition, "sad", _sadPrompt),
                FlowEdge.Connect(_happyPrompt, _output),
                FlowEdge.Connect(_sadPrompt, _output),
            ]);
    }
}
