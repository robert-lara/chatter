using Chatter.Application.Flows;
using Chatter.Domain.Chats;
using Chatter.Domain.Flows;
using Chatter.Infrastructure.Prompts;

namespace Chatter.Tests.Flows;

public sealed class FlowRunnerTests
{
    private readonly RecordingPromptRunner _promptRunner = new();
    private readonly FlowRunner _runner;

    public FlowRunnerTests()
    {
        _runner = new FlowRunner(_promptRunner, [new MockConditionEvaluator(EvaluatorKind.Anthropic)]);
    }

    [Fact]
    public async Task RunAsync_DefaultFlow_ReturnsUserMessageUnchanged()
    {
        var flow = Flow.CreateDefault(Guid.NewGuid());

        var output = await _runner.RunAsync(flow, "hello", [], CancellationToken.None);

        Assert.Equal("hello", output);
        Assert.Empty(_promptRunner.Requests);
    }

    [Fact]
    public async Task RunAsync_AddPrompt_PutsPromptTextBeforeInputWithoutCallingModel()
    {
        var flow = BuildChain(FlowNode.CreateAddPrompt("Translate to French:"));

        var output = await _runner.RunAsync(flow, "hello", [], CancellationToken.None);

        Assert.Equal("Translate to French:\nhello", output);
        Assert.Empty(_promptRunner.Requests);
    }

    [Fact]
    public async Task RunAsync_RunPrompt_ReturnsModelReplyForInput()
    {
        var flow = BuildChain(FlowNode.CreateRunPrompt("Fix spelling"));

        var output = await _runner.RunAsync(flow, "teh cat", [], CancellationToken.None);

        Assert.Equal("reply to <teh cat> under <Fix spelling>", output);
        var request = Assert.Single(_promptRunner.Requests);
        Assert.Equal("Fix spelling", request.Instructions);
        Assert.Equal("teh cat", request.Input);
    }

    [Fact]
    public async Task RunAsync_MixedChain_FeedsEachNodeOutputIntoTheNext()
    {
        var flow = BuildChain(
            FlowNode.CreateRunPrompt("Fix spelling"),
            FlowNode.CreateAddPrompt("Translate:"),
            FlowNode.CreateRunPrompt("Answer"));

        var output = await _runner.RunAsync(flow, "teh cat", [], CancellationToken.None);

        Assert.Equal(2, _promptRunner.Requests.Count);
        Assert.Equal("Translate:\nreply to <teh cat> under <Fix spelling>", _promptRunner.Requests[1].Input);
        Assert.Equal(
            "reply to <Translate:\nreply to <teh cat> under <Fix spelling>> under <Answer>",
            output);
    }

    [Fact]
    public async Task RunAsync_RunPrompt_PassesTheHistoryToTheModelButAddPromptIgnoresIt()
    {
        var flow = BuildChain(FlowNode.CreateAddPrompt("Translate:"), FlowNode.CreateRunPrompt("Answer"));
        var history = new[] { new ConversationTurn(MessageRole.User, "earlier") };

        await _runner.RunAsync(flow, "hello", history, CancellationToken.None);

        Assert.Equal("earlier", Assert.Single(Assert.Single(_promptRunner.Requests).History).Content);
    }

    [Fact]
    public async Task RunAsync_ProviderTakesTooLong_ThrowsFlowRunTimedOutException()
    {
        var runner = new FlowRunner(new HangingPromptRunner(), [], TimeSpan.FromMilliseconds(50));
        var flow = BuildChain(FlowNode.CreateRunPrompt("Answer"));

        await Assert.ThrowsAsync<FlowRunTimedOutException>(() => runner.RunAsync(flow, "hi", [], CancellationToken.None));
    }

    [Fact]
    public async Task RunAsync_CallerCancels_ThrowsCancellationNotATimeout()
    {
        var runner = new FlowRunner(new HangingPromptRunner(), [], TimeSpan.FromMinutes(5));
        var flow = BuildChain(FlowNode.CreateRunPrompt("Answer"));
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => runner.RunAsync(flow, "hi", [], cancellation.Token));
    }

    private sealed class HangingPromptRunner : IPromptRunner
    {
        public async Task<string> RunAsync(PromptRequest request, CancellationToken cancellationToken)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken);
            return string.Empty;
        }
    }

    private static Flow BuildChain(params FlowNode[] promptNodes)
    {
        var input = FlowNode.CreateInput();
        var output = FlowNode.CreateOutput();
        var nodes = new List<FlowNode> { input };
        nodes.AddRange(promptNodes);
        nodes.Add(output);

        var edges = new List<FlowEdge>();
        for (var index = 0; index < nodes.Count - 1; index++)
        {
            edges.Add(FlowEdge.Connect(nodes[index], nodes[index + 1]));
        }

        return Flow.Create(Guid.NewGuid(), nodes, edges);
    }
}
