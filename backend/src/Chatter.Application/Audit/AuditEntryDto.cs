namespace Chatter.Application.Audit;

public sealed record AuditEntryDto(Guid Id, string Action, string Actor, string Subject, DateTime OccurredAtUtc);
