namespace Chatter.Api.Contracts;

public sealed record TwoFactorSetupResponse(string SharedKey, string OtpAuthUri);
