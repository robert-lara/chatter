namespace Chatter.Application.TwoFactor;

public sealed record TwoFactorStatusDto(bool IsEnabled, bool IsRequired, int RecoveryCodesLeft);
