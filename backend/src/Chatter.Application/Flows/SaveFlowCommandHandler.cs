using Chatter.Application.Abstractions;
using Chatter.Application.Chats;
using Chatter.Application.Security;
using Chatter.Domain.Flows;

namespace Chatter.Application.Flows;

public sealed class SaveFlowCommandHandler : ICommandHandler<SaveFlowCommand, int>
{
    private readonly IChatRepository _chatRepository;
    private readonly IFlowRepository _flowRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _auditLog;

    public SaveFlowCommandHandler(IChatRepository chatRepository,
        IFlowRepository flowRepository,
        ICurrentUser currentUser,
        IAuditLog auditLog)
    {
        _chatRepository = chatRepository;
        _flowRepository = flowRepository;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    public async Task<int> HandleAsync(SaveFlowCommand command, CancellationToken cancellationToken)
    {
        await _chatRepository.EnsureExistsAsync(command.ChatId, _currentUser.Id, cancellationToken);

        var nodes = command.Nodes
            .Select(node => FlowNode.Create(node.Id, node.Kind, node.PromptText, node.X, node.Y, node.Answers, node.Evaluator))
            .ToList();
        var edges = command.Edges
            .Select(edge => FlowEdge.Connect(edge.SourceNodeId, edge.TargetNodeId, edge.Answer))
            .ToList();
        var flow = Flow.Create(command.ChatId, nodes, edges, command.ExpectedRevision + 1);

        await _flowRepository.ReplaceAsync(flow, command.ExpectedRevision, cancellationToken);
        await _auditLog.RecordAsync(
            new AuditEvent(AuditAction.FlowSaved, _currentUser.Email, command.ChatId.ToString()),
            cancellationToken);
        return flow.Revision;
    }
}
