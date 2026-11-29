namespace Chatter.Api.Contracts;

public sealed record SaveFlowRequest(
    int Revision,
    IReadOnlyList<SaveFlowNodeRequest>? Nodes,
    IReadOnlyList<SaveFlowEdgeRequest>? Edges);
