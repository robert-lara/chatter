namespace Chatter.Application.Invitations;

public interface IInvitationTokens
{
    string Create();

    string Hash(string token);
}
