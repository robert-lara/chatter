using Chatter.Application.Health;

namespace Chatter.Infrastructure.Persistence;

public sealed class DatabaseReadinessCheck : IReadinessCheck
{
    private readonly ChatterDbContext _dbContext;

    public DatabaseReadinessCheck(ChatterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> IsReadyAsync(CancellationToken cancellationToken)
    {
        return _dbContext.Database.CanConnectAsync(cancellationToken);
    }
}
