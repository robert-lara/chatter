namespace Chatter.Application.Users;

public sealed record LoginResultDto(UserDto User, bool RequiresTwoFactor);
