namespace Chatter.Domain.Flows;

public sealed class Flow
{
    private const double DefaultX = 100;
    private const double DefaultInputY = 80;
    private const double DefaultOutputY = 320;

    private readonly List<FlowNode> _nodes = new();
    private readonly List<FlowEdge> _edges = new();

    private Flow()
    {
    }

    private Flow(Guid chatId, IReadOnlyList<FlowNode> nodes, IReadOnlyList<FlowEdge> edges, int revision)
    {
        Id = Guid.NewGuid();
        ChatId = chatId;
        Revision = revision;
        _nodes.AddRange(nodes);
        _edges.AddRange(edges);
    }

    public Guid Id { get; private set; }

    public Guid ChatId { get; private set; }

    public int Revision { get; private set; }

    public IReadOnlyList<FlowNode> Nodes => _nodes;

    public IReadOnlyList<FlowEdge> Edges => _edges;

    public static Flow Create(Guid chatId, IReadOnlyList<FlowNode> nodes, IReadOnlyList<FlowEdge> edges, int revision = 1)
    {
        var problems = FlowStructureChecker.FindProblems(nodes, edges);

        if (problems.Count > 0)
        {
            throw new InvalidFlowException(problems);
        }

        return new Flow(chatId, nodes, edges, revision);
    }

    public static Flow CreateDefault(Guid chatId)
    {
        var input = FlowNode.Create(Guid.NewGuid(), NodeKind.Input, string.Empty, DefaultX, DefaultInputY);
        var output = FlowNode.Create(Guid.NewGuid(), NodeKind.Output, string.Empty, DefaultX, DefaultOutputY);

        return Create(chatId, [input, output], [FlowEdge.Connect(input, output)], revision: 0);
    }

    public FlowNode InputNode => _nodes.Single(node => node.Kind == NodeKind.Input);

    public FlowNode NextNode(FlowNode node, string? answer)
    {
        var edge = _edges.Single(candidate =>
            candidate.SourceNodeId == node.Id && string.Equals(candidate.Answer, answer, StringComparison.Ordinal));
        return _nodes.Single(candidate => candidate.Id == edge.TargetNodeId);
    }

    public IReadOnlyList<FlowNode> InExecutionOrder()
    {
        return FlowGraph.TopologicalOrder(_nodes, _edges);
    }
}
