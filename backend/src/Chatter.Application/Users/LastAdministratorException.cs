namespace Chatter.Application.Users;

public sealed class LastAdministratorException : Exception
{
    public LastAdministratorException()
        : base("There must always be at least one active administrator.")
    {
    }
}
