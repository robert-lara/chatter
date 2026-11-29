using Chatter.Application.Flows;
using Chatter.Domain.Flows;
using Chatter.Infrastructure.Prompts;

namespace Chatter.Tests.Flows;

public sealed class MockConditionEvaluatorTests
{
    private readonly MockConditionEvaluator _evaluator = new(EvaluatorKind.Anthropic);

    [Fact]
    public async Task ChooseAnswerAsync_InputMentionsAnAnswer_ReturnsThatAnswer()
    {
        var request = new ConditionRequest("Mood?", "I am SAD", ["happy", "sad"]);

        Assert.Equal("sad", await _evaluator.ChooseAnswerAsync(request, CancellationToken.None));
    }

    [Fact]
    public async Task ChooseAnswerAsync_InputMentionsNoAnswer_ReturnsTheFirstAnswer()
    {
        var request = new ConditionRequest("Mood?", "hello", ["happy", "sad"]);

        Assert.Equal("happy", await _evaluator.ChooseAnswerAsync(request, CancellationToken.None));
    }
}
