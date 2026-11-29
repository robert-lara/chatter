namespace Chatter.Application.Users;

public sealed record LoginCommand(string Email, string Password);
