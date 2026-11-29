namespace Chatter.Application.Security;

public sealed class NotSignedInException : Exception
{
    public NotSignedInException()
        : base("You must sign in first.")
    {
    }
}
