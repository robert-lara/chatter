namespace Chatter.Api.Contracts;

public sealed record AcceptInvitationRequest(string? Token, string? Password);
