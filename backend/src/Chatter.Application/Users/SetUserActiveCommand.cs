namespace Chatter.Application.Users;

public sealed record SetUserActiveCommand(Guid UserId, bool IsActive);
