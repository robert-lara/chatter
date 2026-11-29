using Chatter.Domain.Users;

namespace Chatter.Application.Users;

public sealed record UserDto(
    Guid Id,
    string Email,
    UserRole Role,
    bool IsActive,
    bool IsTwoFactorEnabled,
    DateTime CreatedAtUtc);
