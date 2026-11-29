namespace Chatter.Domain.Flows;

public sealed class PromptTextTooLongException : Exception
{
    public PromptTextTooLongException()
        : base($"The prompt text must not be longer than {FlowNode.MaximumPromptLength} characters.")
    {
    }
}
