namespace Chatter.Application.Users;

public sealed class InvalidTwoFactorCodeException : Exception
{
    public InvalidTwoFactorCodeException()
        : base("That code is not right, or the sign-in took too long. Start again.")
    {
    }
}
