namespace Chatter.Api.Contracts;

public sealed record InvitationLinkResponse(string Token, DateTime ExpiresAtUtc);
