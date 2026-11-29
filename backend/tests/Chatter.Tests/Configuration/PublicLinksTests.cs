using Chatter.Application.Links;

namespace Chatter.Tests.Configuration;

public sealed class PublicLinksTests
{
    private readonly PublicLinks _links = new("https://chat.example.com/");

    [Fact]
    public void Invitation_Token_BuildsALinkFromThePublicUrl()
    {
        Assert.Equal("https://chat.example.com/invite/abc-123", _links.Invitation("abc-123"));
    }

    [Fact]
    public void PasswordReset_EmailAndToken_AreEscaped()
    {
        var link = _links.PasswordReset("a+b@example.com", "x/y+z=");

        Assert.Equal("https://chat.example.com/reset-password?email=a%2Bb%40example.com&token=x%2Fy%2Bz%3D", link);
    }
}
