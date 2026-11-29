namespace Chatter.Api.Contracts;

public sealed record FlowResponse(int Revision, IReadOnlyList<FlowNodeResponse> Nodes, IReadOnlyList<FlowEdgeResponse> Edges);
