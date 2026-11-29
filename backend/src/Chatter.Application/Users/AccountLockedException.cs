namespace Chatter.Application.Users;

public sealed class AccountLockedException : Exception
{
    public AccountLockedException()
        : base("Too many failed sign-in attempts. Try again in 15 minutes.")
    {
    }
}
