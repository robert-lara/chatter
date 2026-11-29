namespace Chatter.Api.Contracts;

public sealed record MessageResponse(Guid Id, string Role, string Content, DateTime CreatedAtUtc);
