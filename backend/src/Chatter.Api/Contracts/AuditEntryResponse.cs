namespace Chatter.Api.Contracts;

public sealed record AuditEntryResponse(Guid Id, string Action, string Actor, string Subject, DateTime OccurredAtUtc);
