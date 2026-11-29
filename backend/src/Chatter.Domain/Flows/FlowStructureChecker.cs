namespace Chatter.Domain.Flows;

internal static class FlowStructureChecker
{
    private const int MinimumAnswerCount = 2;
    private const int MaximumAnswerCount = 10;
    private const int MaximumAnswerLength = 100;
    private const int MaximumNodeCount = 50;
    private const int MaximumEdgeCount = 100;
    private const string TooManyNodesMessage = "The flow can have at most 50 steps.";
    private const string TooManyConnectionsMessage = "The flow can have at most 100 connections.";
    private const string ExactlyOneInputMessage = "The flow must have exactly one Input node.";
    private const string ExactlyOneOutputMessage = "The flow must have exactly one Output node.";
    private const string UnknownNodeMessage = "Every connection must join two nodes that belong to the flow.";
    private const string LoopMessage = "The flow must not contain loops.";
    private const string UnreachableMessage = "Every node must be reachable from the Input node.";

    public static IReadOnlyList<string> FindProblems(IReadOnlyList<FlowNode> nodes, IReadOnlyList<FlowEdge> edges)
    {
        var problems = new List<string>();

        if (nodes.Count > MaximumNodeCount)
        {
            problems.Add(TooManyNodesMessage);
        }

        if (edges.Count > MaximumEdgeCount)
        {
            problems.Add(TooManyConnectionsMessage);
        }

        if (nodes.Count(node => node.Kind == NodeKind.Input) != 1)
        {
            problems.Add(ExactlyOneInputMessage);
        }

        if (nodes.Count(node => node.Kind == NodeKind.Output) != 1)
        {
            problems.Add(ExactlyOneOutputMessage);
        }

        if (!AllEdgesJoinKnownNodes(nodes, edges))
        {
            problems.Add(UnknownNodeMessage);
        }

        if (problems.Count > 0)
        {
            return problems;
        }

        problems.AddRange(nodes.SelectMany(node => FindNodeProblems(node, edges)));

        if (problems.Count > 0)
        {
            return problems;
        }

        if (!FlowGraph.IsAcyclic(nodes, edges))
        {
            problems.Add(LoopMessage);
        }
        else if (!FlowGraph.AllReachableFrom(nodes.Single(node => node.Kind == NodeKind.Input), nodes, edges))
        {
            problems.Add(UnreachableMessage);
        }

        return problems;
    }

    private static bool AllEdgesJoinKnownNodes(IReadOnlyList<FlowNode> nodes, IReadOnlyList<FlowEdge> edges)
    {
        var nodeIds = nodes.Select(node => node.Id).ToHashSet();
        return edges.All(edge => nodeIds.Contains(edge.SourceNodeId) && nodeIds.Contains(edge.TargetNodeId));
    }

    private static IEnumerable<string> FindNodeProblems(FlowNode node, IReadOnlyList<FlowEdge> edges)
    {
        var incoming = edges.Where(edge => edge.TargetNodeId == node.Id).ToList();
        var outgoing = edges.Where(edge => edge.SourceNodeId == node.Id).ToList();

        if (node.Kind == NodeKind.Input && incoming.Count > 0)
        {
            yield return $"{Describe(node)} must not have incoming connections.";
        }

        if (node.Kind != NodeKind.Input && incoming.Count == 0)
        {
            yield return $"{Describe(node)} must have at least one incoming connection.";
        }

        foreach (var problem in FindOutgoingProblems(node, outgoing))
        {
            yield return problem;
        }
    }

    private static IEnumerable<string> FindOutgoingProblems(FlowNode node, IReadOnlyList<FlowEdge> outgoing)
    {
        if (node.Kind == NodeKind.Output)
        {
            return outgoing.Count == 0 ? [] : [$"{Describe(node)} must not have outgoing connections."];
        }

        if (node.Kind == NodeKind.Condition)
        {
            return FindConditionProblems(node, outgoing);
        }

        var isSingleUnlabelled = outgoing.Count == 1 && outgoing[0].Answer is null;
        return isSingleUnlabelled ? [] : [$"{Describe(node)} must have exactly one outgoing connection."];
    }

    private static IEnumerable<string> FindConditionProblems(FlowNode node, IReadOnlyList<FlowEdge> outgoing)
    {
        var answers = node.Answers;

        if (answers.Count < MinimumAnswerCount)
        {
            yield return $"{Describe(node)} needs at least {MinimumAnswerCount} answers.";
            yield break;
        }

        if (answers.Count > MaximumAnswerCount)
        {
            yield return $"{Describe(node)} can have at most {MaximumAnswerCount} answers.";
            yield break;
        }

        if (answers.Any(answer => answer.Length > MaximumAnswerLength))
        {
            yield return $"{Describe(node)} has an answer longer than {MaximumAnswerLength} characters.";
            yield break;
        }

        if (answers.Any(string.IsNullOrWhiteSpace))
        {
            yield return $"{Describe(node)} must not have blank answers.";
            yield break;
        }

        if (answers.Distinct(StringComparer.OrdinalIgnoreCase).Count() != answers.Count)
        {
            yield return $"{Describe(node)} must not have duplicate answers.";
            yield break;
        }

        foreach (var answer in answers)
        {
            var matching = outgoing.Count(edge => string.Equals(edge.Answer, answer, StringComparison.Ordinal));

            if (matching != 1)
            {
                yield return $"{Describe(node)} must connect the answer \"{answer}\" to exactly one node.";
            }
        }

        if (outgoing.Any(edge => edge.Answer is null || !answers.Contains(edge.Answer)))
        {
            yield return $"{Describe(node)} has a connection that does not belong to one of its answers.";
        }
    }

    private static string Describe(FlowNode node)
    {
        return node.PromptText.Length == 0
            ? $"The {node.Kind} node"
            : $"The {node.Kind} node \"{node.PromptText}\"";
    }
}
