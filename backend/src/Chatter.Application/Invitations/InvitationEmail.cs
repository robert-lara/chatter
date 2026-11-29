using Chatter.Application.Email;

namespace Chatter.Application.Invitations;

public static class InvitationEmail
{
    public static EmailMessage Create(string to, string link)
    {
        var body = "You have been invited to Chatter.\n\n" +
            $"Open this link to choose your password:\n{link}\n\n" +
            "The link works once and expires in 7 days.";

        return new EmailMessage(to, "You are invited to Chatter", body);
    }
}
