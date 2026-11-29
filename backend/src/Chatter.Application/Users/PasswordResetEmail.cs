using Chatter.Application.Email;

namespace Chatter.Application.Users;

public static class PasswordResetEmail
{
    public static EmailMessage Create(string to, string link)
    {
        var body = "Someone asked to reset the password for your Chatter account.\n\n" +
            $"Open this link to choose a new password:\n{link}\n\n" +
            "The link expires in 2 hours. If you did not ask for this, you can ignore this email.";

        return new EmailMessage(to, "Reset your Chatter password", body);
    }
}
