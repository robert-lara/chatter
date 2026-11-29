namespace Chatter.Domain.Flows;

internal static class FlowGraph
{
    public static IReadOnlyList<FlowNode> TopologicalOrder(
        IReadOnlyList<FlowNode> nodes,
        IReadOnlyList<FlowEdge> edges)
    {
        var incomingCounts = nodes.ToDictionary(node => node.Id, node => edges.Count(edge => edge.TargetNodeId == node.Id));
        var ready = new Queue<FlowNode>(nodes.Where(node => incomingCounts[node.Id] == 0));
        var ordered = new List<FlowNode>();

        while (ready.Count > 0)
        {
            var node = ready.Dequeue();
            ordered.Add(node);

            foreach (var edge in edges.Where(edge => edge.SourceNodeId == node.Id))
            {
                incomingCounts[edge.TargetNodeId]--;

                if (incomingCounts[edge.TargetNodeId] == 0)
                {
                    ready.Enqueue(nodes.First(candidate => candidate.Id == edge.TargetNodeId));
                }
            }
        }

        return ordered;
    }

    public static bool IsAcyclic(IReadOnlyList<FlowNode> nodes, IReadOnlyList<FlowEdge> edges)
    {
        return TopologicalOrder(nodes, edges).Count == nodes.Count;
    }

    public static bool AllReachableFrom(FlowNode start, IReadOnlyList<FlowNode> nodes, IReadOnlyList<FlowEdge> edges)
    {
        var reached = new HashSet<Guid> { start.Id };
        var pending = new Stack<Guid>();
        pending.Push(start.Id);

        while (pending.Count > 0)
        {
            var current = pending.Pop();

            foreach (var edge in edges.Where(edge => edge.SourceNodeId == current))
            {
                if (reached.Add(edge.TargetNodeId))
                {
                    pending.Push(edge.TargetNodeId);
                }
            }
        }

        return nodes.All(node => reached.Contains(node.Id));
    }
}
