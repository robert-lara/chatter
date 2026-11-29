using Chatter.Application.Security;
using Chatter.Domain.Security;
using Chatter.Infrastructure.Persistence;

namespace Chatter.Infrastructure.Security;

public sealed class DbAuditLog : IAuditLog
{
    private const int MaximumFieldLength = 256;

    private readonly ChatterDbContext _dbContext;
    private readonly TimeProvider _timeProvider;

    public DbAuditLog(ChatterDbContext dbContext, TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _timeProvider = timeProvider;
    }

    public async Task RecordAsync(AuditEvent auditEvent, CancellationToken cancellationToken)
    {
        var entry = AuditEntry.Create(
            auditEvent.Action.ToString(),
            Shorten(auditEvent.Actor),
            Shorten(auditEvent.Subject),
            _timeProvider.GetUtcNow().UtcDateTime);

        _dbContext.AuditEntries.Add(entry);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static string Shorten(string text)
    {
        return text.Length <= MaximumFieldLength ? text : text[..MaximumFieldLength];
    }
}
