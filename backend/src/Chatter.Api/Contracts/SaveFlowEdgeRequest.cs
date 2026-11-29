namespace Chatter.Api.Contracts;

public sealed record SaveFlowEdgeRequest(Guid SourceNodeId, Guid TargetNodeId, string? Answer);
