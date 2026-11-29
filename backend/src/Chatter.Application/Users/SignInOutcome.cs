namespace Chatter.Application.Users;

public sealed record SignInOutcome(Guid UserId, bool RequiresTwoFactor);
