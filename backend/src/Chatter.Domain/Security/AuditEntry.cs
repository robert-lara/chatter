namespace Chatter.Domain.Security;

public sealed class AuditEntry
{
    private AuditEntry()
    {
        Action = string.Empty;
        Actor = string.Empty;
        Subject = string.Empty;
    }

    private AuditEntry(string action, string actor, string subject, DateTime occurredAtUtc)
    {
        Id = Guid.NewGuid();
        Action = action;
        Actor = actor;
        Subject = subject;
        OccurredAtUtc = occurredAtUtc;
    }

    public Guid Id { get; private set; }

    public string Action { get; private set; }

    public string Actor { get; private set; }

    public string Subject { get; private set; }

    public DateTime OccurredAtUtc { get; private set; }

    public static AuditEntry Create(string action, string actor, string subject, DateTime occurredAtUtc)
    {
        return new AuditEntry(action, actor, subject, occurredAtUtc);
    }
}
