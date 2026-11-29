namespace Chatter.Application.TwoFactor;

public sealed class TwoFactorRequiredException : Exception
{
    public TwoFactorRequiredException()
        : base("Two-factor sign-in is required for everyone, so it cannot be turned off.")
    {
    }
}
