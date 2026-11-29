namespace Chatter.Domain.Users;

public sealed class InvitationNotUsableException : Exception
{
    public InvitationNotUsableException()
        : base("This invitation is invalid or has expired.")
    {
    }
}
