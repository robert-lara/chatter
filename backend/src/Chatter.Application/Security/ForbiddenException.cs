namespace Chatter.Application.Security;

public sealed class ForbiddenException : Exception
{
    public ForbiddenException()
        : base("You do not have permission to do that.")
    {
    }
}
