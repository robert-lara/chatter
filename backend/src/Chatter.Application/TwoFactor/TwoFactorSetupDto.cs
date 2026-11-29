namespace Chatter.Application.TwoFactor;

public sealed record TwoFactorSetupDto(string SharedKey, string OtpAuthUri);
