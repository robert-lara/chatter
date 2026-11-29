using Chatter.Domain.Users;

namespace Chatter.Api.Contracts;

public sealed record CreateInvitationRequest(string? Email, UserRole Role);
