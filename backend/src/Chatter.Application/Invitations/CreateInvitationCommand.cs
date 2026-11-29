using Chatter.Domain.Users;

namespace Chatter.Application.Invitations;

public sealed record CreateInvitationCommand(string Email, UserRole Role);
