using System.Security.Cryptography;
using System.Text;
using Chatter.Application.Invitations;
using Microsoft.AspNetCore.WebUtilities;

namespace Chatter.Infrastructure.Security;

public sealed class InvitationTokens : IInvitationTokens
{
    private const int TokenByteCount = 32;

    public string Create()
    {
        return WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(TokenByteCount));
    }

    public string Hash(string token)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
