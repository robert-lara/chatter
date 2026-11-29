using Chatter.Domain.Flows;

namespace Chatter.Tests.Flows;

public sealed class FlowTests
{
    private readonly Guid _chatId = Guid.NewGuid();

    [Fact]
    public void CreateDefault_NewChat_ConnectsInputDirectlyToOutput()
    {
        var flow = Flow.CreateDefault(_chatId);

        var kinds = flow.InExecutionOrder().Select(node => node.Kind).ToList();
        Assert.Equal(new[] { NodeKind.Input, NodeKind.Output }, kinds);
        Assert.Equal(_chatId, flow.ChatId);
    }

    [Fact]
    public void Create_ChainWithPrompts_ReturnsNodesInChainOrder()
    {
        var input = FlowNode.CreateInput();
        var first = FlowNode.CreateAddPrompt("First");
        var second = FlowNode.CreateRunPrompt("Second");
        var output = FlowNode.CreateOutput();

        var flow = Flow.Create(
            _chatId,
            [output, second, input, first],
            [FlowEdge.Connect(second, output), FlowEdge.Connect(input, first), FlowEdge.Connect(first, second)]);

        Assert.Equal(new[] { input.Id, first.Id, second.Id, output.Id }, flow.InExecutionOrder().Select(node => node.Id));
    }

    [Fact]
    public void Create_NoInputNode_ThrowsInvalidFlowException()
    {
        var output = FlowNode.CreateOutput();

        Assert.Throws<InvalidFlowException>(() => Flow.Create(_chatId, [output], []));
    }

    [Fact]
    public void Create_TwoOutputNodes_ThrowsInvalidFlowException()
    {
        var input = FlowNode.CreateInput();
        var firstOutput = FlowNode.CreateOutput();
        var secondOutput = FlowNode.CreateOutput();

        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [input, firstOutput, secondOutput],
            [FlowEdge.Connect(input, firstOutput), FlowEdge.Connect(input, secondOutput)]));
    }

    [Fact]
    public void Create_InputNotConnected_ThrowsInvalidFlowException()
    {
        var input = FlowNode.CreateInput();
        var output = FlowNode.CreateOutput();

        Assert.Throws<InvalidFlowException>(() => Flow.Create(_chatId, [input, output], []));
    }

    [Fact]
    public void Create_PromptNodeNotConnected_ThrowsInvalidFlowException()
    {
        var input = FlowNode.CreateInput();
        var loose = FlowNode.CreateAddPrompt("Loose");
        var output = FlowNode.CreateOutput();

        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [input, loose, output],
            [FlowEdge.Connect(input, output)]));
    }

    [Fact]
    public void Create_NodeWithTwoOutgoingConnections_ThrowsInvalidFlowException()
    {
        var input = FlowNode.CreateInput();
        var prompt = FlowNode.CreateAddPrompt("Branch");
        var output = FlowNode.CreateOutput();

        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [input, prompt, output],
            [FlowEdge.Connect(input, prompt), FlowEdge.Connect(input, output), FlowEdge.Connect(prompt, output)]));
    }

    [Fact]
    public void Create_DetachedLoopOfPrompts_ThrowsInvalidFlowException()
    {
        var input = FlowNode.CreateInput();
        var output = FlowNode.CreateOutput();
        var loopA = FlowNode.CreateAddPrompt("A");
        var loopB = FlowNode.CreateAddPrompt("B");

        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [input, output, loopA, loopB],
            [FlowEdge.Connect(input, output), FlowEdge.Connect(loopA, loopB), FlowEdge.Connect(loopB, loopA)]));
    }

    [Fact]
    public void Create_ConnectionToNodeOutsideFlow_ThrowsInvalidFlowException()
    {
        var input = FlowNode.CreateInput();
        var output = FlowNode.CreateOutput();
        var stranger = FlowNode.CreateAddPrompt("Stranger");

        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [input, output],
            [FlowEdge.Connect(input, stranger), FlowEdge.Connect(input, output)]));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void CreateAddPrompt_BlankText_ThrowsEmptyPromptTextException(string blankText)
    {
        Assert.Throws<EmptyPromptTextException>(() => FlowNode.CreateAddPrompt(blankText));
    }

    [Fact]
    public void CreateRunPrompt_BlankText_ThrowsEmptyPromptTextException()
    {
        Assert.Throws<EmptyPromptTextException>(() => FlowNode.CreateRunPrompt(" "));
    }

    [Fact]
    public void Create_MoreThanFiftySteps_ThrowsInvalidFlowException()
    {
        var input = FlowNode.CreateInput();
        var output = FlowNode.CreateOutput();
        var steps = Enumerable.Range(0, 50).Select(index => FlowNode.CreateAddPrompt($"Step {index}")).ToList();
        var nodes = new List<FlowNode> { input };
        nodes.AddRange(steps);
        nodes.Add(output);
        var edges = nodes.Zip(nodes.Skip(1), FlowEdge.Connect).ToList();

        var exception = Assert.Throws<InvalidFlowException>(() => Flow.Create(_chatId, nodes, edges));

        Assert.Contains("at most 50 steps", exception.Message);
    }

    [Fact]
    public void CreateRunPrompt_TextLongerThanTheLimit_Throws()
    {
        var tooLong = new string('a', FlowNode.MaximumPromptLength + 1);

        Assert.Throws<PromptTextTooLongException>(() => FlowNode.CreateRunPrompt(tooLong));
    }

    [Fact]
    public void CreateDefault_NewChat_HasRevisionZeroAndASavedFlowStartsAtOne()
    {
        Assert.Equal(0, Flow.CreateDefault(_chatId).Revision);
        var input = FlowNode.CreateInput();
        var output = FlowNode.CreateOutput();
        Assert.Equal(1, Flow.Create(_chatId, [input, output], [FlowEdge.Connect(input, output)]).Revision);
    }
}
