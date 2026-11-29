namespace Chatter.Application.Flows;

public sealed class FlowChangedException : Exception
{
    public FlowChangedException()
        : base("This flow was changed somewhere else. Reload the page to see the latest version.")
    {
    }
}
