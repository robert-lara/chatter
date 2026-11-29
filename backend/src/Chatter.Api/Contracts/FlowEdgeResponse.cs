namespace Chatter.Api.Contracts;

public sealed record FlowEdgeResponse(Guid Id, Guid SourceNodeId, Guid TargetNodeId, string? Answer);
