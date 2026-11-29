namespace Chatter.Application.Links;

public sealed class PublicLinks
{
    private readonly string _baseUrl;

    public PublicLinks(string baseUrl)
    {
        _baseUrl = baseUrl.TrimEnd('/');
    }

    public string Invitation(string token)
    {
        return $"{_baseUrl}/invite/{Uri.EscapeDataString(token)}";
    }

    public string PasswordReset(string email, string token)
    {
        return $"{_baseUrl}/reset-password?email={Uri.EscapeDataString(email)}&token={Uri.EscapeDataString(token)}";
    }
}
