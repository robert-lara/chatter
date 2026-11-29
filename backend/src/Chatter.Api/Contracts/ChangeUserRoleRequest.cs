using Chatter.Domain.Users;

namespace Chatter.Api.Contracts;

public sealed record ChangeUserRoleRequest(UserRole Role);
