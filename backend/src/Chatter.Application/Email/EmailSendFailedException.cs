namespace Chatter.Application.Email;

public sealed class EmailSendFailedException : Exception
{
    public EmailSendFailedException(string detail)
        : base($"The email could not be sent: {detail}")
    {
    }
}
