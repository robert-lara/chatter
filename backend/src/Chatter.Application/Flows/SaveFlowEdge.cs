namespace Chatter.Application.Flows;

public sealed record SaveFlowEdge(Guid SourceNodeId, Guid TargetNodeId, string? Answer);
