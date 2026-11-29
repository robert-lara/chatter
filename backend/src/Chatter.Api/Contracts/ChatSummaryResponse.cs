namespace Chatter.Api.Contracts;

public sealed record ChatSummaryResponse(Guid Id, string Title, DateTime CreatedAtUtc);
