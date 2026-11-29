namespace Chatter.Application.Users;

public sealed record ChangeOwnPasswordCommand(string CurrentPassword, string NewPassword);
