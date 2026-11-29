using Chatter.Application.Security;

namespace Chatter.Tests.Security;

public sealed class RecordingAuditLog : IAuditLog
{
    private readonly List<AuditEvent> _events = new();

    public IReadOnlyList<AuditEvent> Events => _events;

    public Task RecordAsync(AuditEvent auditEvent, CancellationToken cancellationToken)
    {
        _events.Add(auditEvent);
        return Task.CompletedTask;
    }
}
