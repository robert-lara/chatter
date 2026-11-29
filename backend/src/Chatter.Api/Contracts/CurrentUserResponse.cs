namespace Chatter.Api.Contracts;

public sealed record CurrentUserResponse(
    Guid Id,
    string Email,
    string Role,
    bool IsActive,
    bool IsTwoFactorEnabled,
    DateTime CreatedAtUtc,
    bool RequiresTwoFactorSetup);
