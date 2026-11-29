using Chatter.Application.Abstractions;

namespace Chatter.Application.Audit;

public sealed class ListAuditLogQueryHandler : IQueryHandler<ListAuditLogQuery, IReadOnlyList<AuditEntryDto>>
{
    private const int RecentEntryCount = 200;

    private readonly IAuditLogReader _auditLogReader;

    public ListAuditLogQueryHandler(IAuditLogReader auditLogReader)
    {
        _auditLogReader = auditLogReader;
    }

    public Task<IReadOnlyList<AuditEntryDto>> HandleAsync(ListAuditLogQuery query, CancellationToken cancellationToken)
    {
        return _auditLogReader.ListRecentAsync(RecentEntryCount, cancellationToken);
    }
}
