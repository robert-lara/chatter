using Chatter.Application.Flows;
using Chatter.Domain.Flows;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Infrastructure.Persistence;

public sealed class FlowRepository : IFlowRepository
{
    private const int DeadlockVictimErrorNumber = 1205;

    private readonly ChatterDbContext _dbContext;

    public FlowRepository(ChatterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Flow> GetByChatIdAsync(Guid chatId, CancellationToken cancellationToken)
    {
        var stored = await _dbContext.Flows
            .Include(flow => flow.Nodes)
            .Include(flow => flow.Edges)
            .FirstOrDefaultAsync(flow => flow.ChatId == chatId, cancellationToken);

        return stored ?? Flow.CreateDefault(chatId);
    }

    public async Task SaveAsync(Flow flow, CancellationToken cancellationToken)
    {
        if (_dbContext.Entry(flow).State == EntityState.Detached)
        {
            _dbContext.Flows.Add(flow);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ReplaceAsync(Flow flow, int expectedRevision, CancellationToken cancellationToken)
    {
        try
        {
            await ReplaceInTransactionAsync(flow, expectedRevision, cancellationToken);
        }
        catch (Exception exception) when (IsDeadlock(exception))
        {
            throw new FlowChangedException();
        }
    }

    private async Task ReplaceInTransactionAsync(Flow flow, int expectedRevision, CancellationToken cancellationToken)
    {
        await using var transaction = await _dbContext.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var storedRevision = await _dbContext.Flows
            .Where(stored => stored.ChatId == flow.ChatId)
            .Select(stored => stored.Revision)
            .SingleOrDefaultAsync(cancellationToken);

        if (storedRevision != expectedRevision)
        {
            throw new FlowChangedException();
        }

        await _dbContext.Flows.Where(stored => stored.ChatId == flow.ChatId).ExecuteDeleteAsync(cancellationToken);
        _dbContext.ChangeTracker.Clear();
        _dbContext.Flows.Add(flow);
        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private static bool IsDeadlock(Exception exception)
    {
        return exception is SqlException { Number: DeadlockVictimErrorNumber }
            || exception.InnerException is SqlException { Number: DeadlockVictimErrorNumber };
    }
}
