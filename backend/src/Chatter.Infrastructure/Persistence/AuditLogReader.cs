using Chatter.Application.Audit;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Infrastructure.Persistence;

public sealed class AuditLogReader : IAuditLogReader
{
    private readonly ChatterDbContext _dbContext;

    public AuditLogReader(ChatterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<AuditEntryDto>> ListRecentAsync(int count, CancellationToken cancellationToken)
    {
        return await _dbContext.AuditEntries
            .AsNoTracking()
            .OrderByDescending(entry => entry.OccurredAtUtc)
            .Take(count)
            .Select(entry => new AuditEntryDto(entry.Id, entry.Action, entry.Actor, entry.Subject, entry.OccurredAtUtc))
            .ToListAsync(cancellationToken);
    }
}
