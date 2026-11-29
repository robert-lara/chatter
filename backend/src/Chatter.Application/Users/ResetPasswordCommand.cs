namespace Chatter.Application.Users;

public sealed record ResetPasswordCommand(string Email, string Token, string NewPassword);
