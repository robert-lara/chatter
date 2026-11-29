namespace Chatter.Domain.Flows;

public sealed class InvalidFlowException : Exception
{
    public InvalidFlowException(IReadOnlyList<string> problems)
        : base("The flow is not valid: " + string.Join(" ", problems))
    {
        Problems = problems;
    }

    public IReadOnlyList<string> Problems { get; }
}
