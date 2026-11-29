using System.Security.Claims;

namespace Chatter.Api.Security;

public static class TwoFactorRule
{
    private const string AuthenticationMethodsClaim = "amr";
    private const string MultiFactorMethod = "mfa";

    public static bool IsSatisfied(ClaimsPrincipal user, bool isRequired)
    {
        return !isRequired || user.HasClaim(AuthenticationMethodsClaim, MultiFactorMethod);
    }
}
