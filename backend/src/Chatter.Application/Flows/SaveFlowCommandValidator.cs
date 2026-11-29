using Chatter.Application.Validation;
using Chatter.Domain.Flows;

namespace Chatter.Application.Flows;

public sealed class SaveFlowCommandValidator : IValidator<SaveFlowCommand>
{
    public IReadOnlyList<ValidationError> Validate(SaveFlowCommand request)
    {
        var errors = new List<ValidationError>();
        var hasBlankPrompt = request.Nodes.Any(node =>
            node.Kind is NodeKind.AddPrompt or NodeKind.RunPrompt or NodeKind.Condition && string.IsNullOrWhiteSpace(node.PromptText));

        if (hasBlankPrompt)
        {
            errors.Add(new ValidationError(nameof(request.Nodes), "Every prompt node needs prompt text."));
        }

        if (request.Nodes.Any(node => node.PromptText.Length > FlowNode.MaximumPromptLength))
        {
            errors.Add(new ValidationError(
                nameof(request.Nodes),
                $"Prompt text must not be longer than {FlowNode.MaximumPromptLength} characters."));
        }

        if (request.Nodes.Select(node => node.Id).Distinct().Count() != request.Nodes.Count)
        {
            errors.Add(new ValidationError(nameof(request.Nodes), "Node ids must be unique."));
        }

        return errors;
    }
}
