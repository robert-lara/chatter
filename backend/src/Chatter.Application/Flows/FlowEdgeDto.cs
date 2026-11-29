namespace Chatter.Application.Flows;

public sealed record FlowEdgeDto(Guid Id, Guid SourceNodeId, Guid TargetNodeId, string? Answer);
