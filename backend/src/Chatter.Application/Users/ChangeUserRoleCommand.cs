using Chatter.Domain.Users;

namespace Chatter.Application.Users;

public sealed record ChangeUserRoleCommand(Guid UserId, UserRole Role);
