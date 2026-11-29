using Chatter.Domain.Flows;

namespace Chatter.Tests.Flows;

public sealed class FlowConditionTests
{
    private readonly Guid _chatId = Guid.NewGuid();
    private readonly FlowNode _input = FlowNode.CreateInput();
    private readonly FlowNode _output = FlowNode.CreateOutput();
    private readonly FlowNode _condition = FlowNode.CreateCondition("Is it a question?", ["Yes", "No"]);
    private readonly FlowNode _yesPrompt = FlowNode.CreateAddPrompt("Answer carefully");
    private readonly FlowNode _noPrompt = FlowNode.CreateAddPrompt("Acknowledge");

    [Fact]
    public void Create_ConditionWithBothAnswersConnectedAndMerging_IsValid()
    {
        var flow = BuildBranchingFlow();

        Assert.Equal(_output.Id, flow.InExecutionOrder()[^1].Id);
    }

    [Fact]
    public void NextNode_ConditionAnswer_FollowsTheConnectionOfThatAnswer()
    {
        var flow = BuildBranchingFlow();

        Assert.Equal(_noPrompt.Id, flow.NextNode(_condition, "No").Id);
    }

    [Fact]
    public void Create_ConditionAnswerNotConnected_ThrowsInvalidFlowException()
    {
        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [_input, _condition, _yesPrompt, _output],
            [
                FlowEdge.Connect(_input, _condition),
                FlowEdge.Connect(_condition, "Yes", _yesPrompt),
                FlowEdge.Connect(_yesPrompt, _output),
            ]));
    }

    [Fact]
    public void Create_ConditionWithOneAnswer_ThrowsInvalidFlowException()
    {
        var single = FlowNode.CreateCondition("Question", ["Only"]);

        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [_input, single, _output],
            [FlowEdge.Connect(_input, single), FlowEdge.Connect(single, "Only", _output)]));
    }

    [Fact]
    public void Create_ConditionWithDuplicateAnswers_ThrowsInvalidFlowException()
    {
        var duplicated = FlowNode.CreateCondition("Question", ["Yes", "yes"]);

        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [_input, duplicated, _output],
            [
                FlowEdge.Connect(_input, duplicated),
                FlowEdge.Connect(duplicated, "Yes", _output),
                FlowEdge.Connect(duplicated, "yes", _output),
            ]));
    }

    [Fact]
    public void Create_ConditionBranchLoopsBack_ThrowsInvalidFlowException()
    {
        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [_input, _condition, _yesPrompt, _output],
            [
                FlowEdge.Connect(_input, _yesPrompt),
                FlowEdge.Connect(_yesPrompt, _condition),
                FlowEdge.Connect(_condition, "Yes", _yesPrompt),
                FlowEdge.Connect(_condition, "No", _output),
            ]));
    }

    [Fact]
    public void Create_LabelledConnectionFromPromptNode_ThrowsInvalidFlowException()
    {
        Assert.Throws<InvalidFlowException>(() => Flow.Create(
            _chatId,
            [_input, _yesPrompt, _output],
            [FlowEdge.Connect(_input, _yesPrompt), FlowEdge.Connect(_yesPrompt, "Yes", _output)]));
    }

    [Fact]
    public void CreateCondition_BlankQuestion_ThrowsEmptyPromptTextException()
    {
        Assert.Throws<EmptyPromptTextException>(() => FlowNode.CreateCondition(" ", ["Yes", "No"]));
    }

    private Flow BuildBranchingFlow()
    {
        return Flow.Create(
            _chatId,
            [_input, _condition, _yesPrompt, _noPrompt, _output],
            [
                FlowEdge.Connect(_input, _condition),
                FlowEdge.Connect(_condition, "Yes", _yesPrompt),
                FlowEdge.Connect(_condition, "No", _noPrompt),
                FlowEdge.Connect(_yesPrompt, _output),
                FlowEdge.Connect(_noPrompt, _output),
            ]);
    }
}
