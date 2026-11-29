namespace Chatter.Domain.Flows;

public sealed class FlowEdge
{
    private FlowEdge()
    {
    }

    private FlowEdge(Guid sourceNodeId, Guid targetNodeId, string? answer)
    {
        Id = Guid.NewGuid();
        SourceNodeId = sourceNodeId;
        TargetNodeId = targetNodeId;
        Answer = answer;
    }

    public Guid Id { get; private set; }

    public Guid SourceNodeId { get; private set; }

    public Guid TargetNodeId { get; private set; }

    public string? Answer { get; private set; }

    public static FlowEdge Connect(FlowNode source, FlowNode target)
    {
        return new FlowEdge(source.Id, target.Id, null);
    }

    public static FlowEdge Connect(FlowNode source, string answer, FlowNode target)
    {
        return new FlowEdge(source.Id, target.Id, answer);
    }

    public static FlowEdge Connect(Guid sourceNodeId, Guid targetNodeId, string? answer = null)
    {
        return new FlowEdge(sourceNodeId, targetNodeId, answer);
    }
}
