using Chatter.Application.Flows;
using Chatter.Domain.Flows;

namespace Chatter.Tests.Flows;

public sealed class SaveFlowCommandValidatorTests
{
    private readonly SaveFlowCommandValidator _validator = new();

    [Fact]
    public void Validate_PromptNodeWithoutText_ReturnsError()
    {
        var command = new SaveFlowCommand(Guid.NewGuid(), 0,
            [new SaveFlowNode(Guid.NewGuid(), NodeKind.AddPrompt, " ", 0, 0, [], EvaluatorKind.Anthropic)],
            []);

        Assert.Single(_validator.Validate(command));
    }

    [Fact]
    public void Validate_DuplicateNodeIds_ReturnsError()
    {
        var id = Guid.NewGuid();
        var command = new SaveFlowCommand(Guid.NewGuid(), 0,
            [
                new SaveFlowNode(id, NodeKind.Input, string.Empty, 0, 0, [], EvaluatorKind.Anthropic),
                new SaveFlowNode(id, NodeKind.Output, string.Empty, 0, 0, [], EvaluatorKind.Anthropic),
            ],
            []);

        Assert.Single(_validator.Validate(command));
    }
}
