namespace Chatter.Application.Users;

public sealed class InvalidCredentialsException : Exception
{
    public InvalidCredentialsException()
        : base("The email or password is wrong.")
    {
    }
}
