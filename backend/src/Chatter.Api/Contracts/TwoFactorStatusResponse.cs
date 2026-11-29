namespace Chatter.Api.Contracts;

public sealed record TwoFactorStatusResponse(bool IsEnabled, bool IsRequired, int RecoveryCodesLeft);
