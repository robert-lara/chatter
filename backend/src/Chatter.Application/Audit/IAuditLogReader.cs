namespace Chatter.Application.Audit;

public interface IAuditLogReader
{
    Task<IReadOnlyList<AuditEntryDto>> ListRecentAsync(int count, CancellationToken cancellationToken);
}
