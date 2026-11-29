using Chatter.Domain.Flows;

namespace Chatter.Application.Flows;

public interface IFlowRepository
{
    Task<Flow> GetByChatIdAsync(Guid chatId, CancellationToken cancellationToken);

    Task SaveAsync(Flow flow, CancellationToken cancellationToken);

    Task ReplaceAsync(Flow flow, int expectedRevision, CancellationToken cancellationToken);
}
