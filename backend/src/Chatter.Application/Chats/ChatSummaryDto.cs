namespace Chatter.Application.Chats;

public sealed record ChatSummaryDto(Guid Id, string Title, DateTime CreatedAtUtc);
