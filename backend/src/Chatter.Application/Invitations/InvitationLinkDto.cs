namespace Chatter.Application.Invitations;

public sealed record InvitationLinkDto(string Token, DateTime ExpiresAtUtc);
