using Chatter.Api.Contracts;
using Chatter.Application.Abstractions;
using Chatter.Application.Flows;

namespace Chatter.Api.Endpoints;

public static class FlowEndpoints
{
    private const string FlowRoute = "/api/chats/{chatId:guid}/flow";

    public static IEndpointRouteBuilder MapFlowEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet(FlowRoute, GetFlowAsync).WithName(nameof(GetFlowAsync));
        routes.MapPut(FlowRoute, SaveFlowAsync).WithName(nameof(SaveFlowAsync));
        return routes;
    }

    private static async Task<IResult> GetFlowAsync(
        Guid chatId,
        IQueryHandler<GetFlowQuery, FlowDto> handler,
        CancellationToken cancellationToken)
    {
        var flow = await handler.HandleAsync(new GetFlowQuery(chatId), cancellationToken);
        var nodes = flow.Nodes
            .Select(node => new FlowNodeResponse(node.Id, node.Kind.ToString(), node.PromptText, node.X, node.Y, node.Answers, node.Evaluator.ToString()))
            .ToList();
        var edges = flow.Edges
            .Select(edge => new FlowEdgeResponse(edge.Id, edge.SourceNodeId, edge.TargetNodeId, edge.Answer))
            .ToList();
        return Results.Ok(new FlowResponse(flow.Revision, nodes, edges));
    }

    private static async Task<IResult> SaveFlowAsync(
        Guid chatId,
        SaveFlowRequest request,
        ICommandHandler<SaveFlowCommand, int> handler,
        CancellationToken cancellationToken)
    {
        var nodes = (request.Nodes ?? [])
            .Select(node => new SaveFlowNode(node.Id, node.Kind, node.PromptText ?? string.Empty, node.X, node.Y, node.Answers ?? [], node.Evaluator))
            .ToList();
        var edges = (request.Edges ?? [])
            .Select(edge => new SaveFlowEdge(edge.SourceNodeId, edge.TargetNodeId, edge.Answer))
            .ToList();
        var revision = await handler.HandleAsync(new SaveFlowCommand(chatId, request.Revision, nodes, edges), cancellationToken);
        return Results.Ok(new SaveFlowResponse(revision));
    }
}
