namespace Chatter.Application.Invitations;

public sealed record AcceptInvitationCommand(string Token, string Password);
