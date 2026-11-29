namespace Chatter.Domain.Flows;

public sealed class EmptyPromptTextException : Exception
{
    public EmptyPromptTextException()
        : base("The prompt text must not be empty.")
    {
    }
}
