namespace Chatter.Api.Contracts;

public sealed record ChatDetailResponse(
    Guid Id,
    string Title,
    DateTime CreatedAtUtc,
    bool UseHistory,
    IReadOnlyList<MessageResponse> Messages);
