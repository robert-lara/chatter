namespace Chatter.Api.Contracts;

public sealed record RecoveryCodesResponse(IReadOnlyList<string> Codes);
