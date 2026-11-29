namespace Chatter.Application.Flows;

public sealed class FlowRunTimedOutException : Exception
{
    public FlowRunTimedOutException()
        : base("The flow took too long and was stopped. Try a shorter flow.")
    {
    }
}
