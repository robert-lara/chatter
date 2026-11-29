namespace Chatter.Application.Users;

public sealed record CurrentUserDto(UserDto User, bool RequiresTwoFactorSetup);
