namespace Chatter.Application.Users;

public sealed class UserNotFoundException : Exception
{
    public UserNotFoundException()
        : base("That user does not exist.")
    {
    }
}
