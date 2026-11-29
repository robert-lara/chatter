using System.Security.Claims;
using Chatter.Application.Security;
using Chatter.Domain.Users;

namespace Chatter.Api.Security;

public sealed class HttpCurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpCurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsSignedIn => Principal?.Identity?.IsAuthenticated == true;

    public bool IsAdmin => Principal?.IsInRole(nameof(UserRole.Admin)) == true;

    public bool IsTwoFactorVerified => Principal is not null && TwoFactorRule.IsSatisfied(Principal, isRequired: true);

    public Guid Id => IsSignedIn ? Guid.Parse(Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!) : throw new NotSignedInException();

    public string Email => Principal?.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

    public UserRole Role => IsAdmin ? UserRole.Admin : UserRole.Member;

    private ClaimsPrincipal? Principal => _httpContextAccessor.HttpContext?.User;
}
