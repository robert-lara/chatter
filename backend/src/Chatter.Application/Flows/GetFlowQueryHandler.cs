using Chatter.Application.Abstractions;
using Chatter.Application.Chats;
using Chatter.Application.Security;

namespace Chatter.Application.Flows;

public sealed class GetFlowQueryHandler : IQueryHandler<GetFlowQuery, FlowDto>
{
    private readonly IChatRepository _chatRepository;
    private readonly IFlowRepository _flowRepository;
    private readonly ICurrentUser _currentUser;

    public GetFlowQueryHandler(IChatRepository chatRepository, IFlowRepository flowRepository, ICurrentUser currentUser)
    {
        _chatRepository = chatRepository;
        _flowRepository = flowRepository;
        _currentUser = currentUser;
    }

    public async Task<FlowDto> HandleAsync(GetFlowQuery query, CancellationToken cancellationToken)
    {
        await _chatRepository.EnsureExistsAsync(query.ChatId, _currentUser.Id, cancellationToken);
        var flow = await _flowRepository.GetByChatIdAsync(query.ChatId, cancellationToken);

        var nodes = flow.Nodes
            .Select(node => new FlowNodeDto(node.Id, node.Kind, node.PromptText, node.X, node.Y, node.Answers, node.Evaluator))
            .ToList();
        var edges = flow.Edges
            .Select(edge => new FlowEdgeDto(edge.Id, edge.SourceNodeId, edge.TargetNodeId, edge.Answer))
            .ToList();
        return new FlowDto(flow.Revision, nodes, edges);
    }
}
