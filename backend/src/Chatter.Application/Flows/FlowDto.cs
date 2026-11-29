namespace Chatter.Application.Flows;

public sealed record FlowDto(int Revision, IReadOnlyList<FlowNodeDto> Nodes, IReadOnlyList<FlowEdgeDto> Edges);
