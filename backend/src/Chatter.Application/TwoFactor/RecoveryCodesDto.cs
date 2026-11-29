namespace Chatter.Application.TwoFactor;

public sealed record RecoveryCodesDto(IReadOnlyList<string> Codes);
