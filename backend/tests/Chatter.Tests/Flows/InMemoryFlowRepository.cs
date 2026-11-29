using Chatter.Application.Flows;
using Chatter.Domain.Flows;

namespace Chatter.Tests.Flows;

public sealed class InMemoryFlowRepository : IFlowRepository
{
    private readonly Dictionary<Guid, Flow> _flows = new();

    public void Store(Flow flow)
    {
        _flows[flow.ChatId] = flow;
    }

    public Task<Flow> GetByChatIdAsync(Guid chatId, CancellationToken cancellationToken)
    {
        var flow = _flows.TryGetValue(chatId, out var stored) ? stored : Flow.CreateDefault(chatId);
        return Task.FromResult(flow);
    }

    public Task ReplaceAsync(Flow flow, int expectedRevision, CancellationToken cancellationToken)
    {
        var storedRevision = _flows.TryGetValue(flow.ChatId, out var stored) ? stored.Revision : 0;

        if (storedRevision != expectedRevision)
        {
            throw new FlowChangedException();
        }

        Store(flow);
        return Task.CompletedTask;
    }

    public Task SaveAsync(Flow flow, CancellationToken cancellationToken)
    {
        Store(flow);
        return Task.CompletedTask;
    }
}
