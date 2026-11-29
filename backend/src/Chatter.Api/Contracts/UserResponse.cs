namespace Chatter.Api.Contracts;

public sealed record UserResponse(
    Guid Id,
    string Email,
    string Role,
    bool IsActive,
    bool IsTwoFactorEnabled,
    DateTime CreatedAtUtc);
