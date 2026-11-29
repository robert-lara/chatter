namespace Chatter.Application.Flows;

public sealed record SaveFlowCommand(
    Guid ChatId,
    int ExpectedRevision,
    IReadOnlyList<SaveFlowNode> Nodes,
    IReadOnlyList<SaveFlowEdge> Edges);
