namespace Chatter.Application.Chats;

public sealed record ChatDetailDto(
    Guid Id,
    string Title,
    DateTime CreatedAtUtc,
    bool UseHistory,
    IReadOnlyList<MessageDto> Messages);
