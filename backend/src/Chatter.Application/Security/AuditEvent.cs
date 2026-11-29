namespace Chatter.Application.Security;

public sealed record AuditEvent(AuditAction Action, string Actor, string Subject);
