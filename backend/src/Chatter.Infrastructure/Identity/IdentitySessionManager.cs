using System.Security.Claims;
using Chatter.Application.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace Chatter.Infrastructure.Identity;

public sealed class IdentitySessionManager : ISessionManager
{
    private const string AuthenticationMethodsClaim = "amr";
    private const string MultiFactorMethod = "mfa";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public IdentitySessionManager(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IHttpContextAccessor httpContextAccessor)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<SignInOutcome> SignInAsync(string email, string password, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email.Trim());

        if (user is null)
        {
            _userManager.PasswordHasher.HashPassword(new ApplicationUser(), password);
            throw new InvalidCredentialsException();
        }

        if (!user.IsActive)
        {
            await RejectInactiveUserAsync(user, password);
        }

        var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: false, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            throw new AccountLockedException();
        }

        if (!result.Succeeded && !result.RequiresTwoFactor)
        {
            throw new InvalidCredentialsException();
        }

        return new SignInOutcome(user.Id, result.RequiresTwoFactor);
    }

    public async Task<Guid> CompleteTwoFactorSignInAsync(string code, CancellationToken cancellationToken)
    {
        var user = await _signInManager.GetTwoFactorAuthenticationUserAsync() ?? throw new InvalidTwoFactorCodeException();
        var result = await _signInManager.TwoFactorAuthenticatorSignInAsync(code, isPersistent: false, rememberClient: false);

        return ReadTwoFactorResult(result, user);
    }

    public async Task<Guid> CompleteRecoveryCodeSignInAsync(string code, CancellationToken cancellationToken)
    {
        var user = await _signInManager.GetTwoFactorAuthenticationUserAsync() ?? throw new InvalidTwoFactorCodeException();
        var result = await _signInManager.TwoFactorRecoveryCodeSignInAsync(code);

        return ReadTwoFactorResult(result, user);
    }

    public async Task StartSessionAsync(Guid userId, CancellationToken cancellationToken)
    {
        await _signInManager.SignInAsync(await FindAsync(userId), isPersistent: false);
    }

    public async Task StartVerifiedSessionAsync(Guid userId, CancellationToken cancellationToken)
    {
        var verified = new Claim(AuthenticationMethodsClaim, MultiFactorMethod);
        await _signInManager.SignInWithClaimsAsync(await FindAsync(userId), isPersistent: false, [verified]);
    }

    public async Task RefreshSessionAsync(Guid userId, CancellationToken cancellationToken)
    {
        await _signInManager.RefreshSignInAsync(await FindAsync(userId));
    }

    public Task SignOutAsync(CancellationToken cancellationToken)
    {
        return _httpContextAccessor.HttpContext!.SignOutAsync(IdentityConstants.ApplicationScheme);
    }

    private async Task RejectInactiveUserAsync(ApplicationUser user, string password)
    {
        var result = await _signInManager.CheckPasswordSignInAsync(user, password, lockoutOnFailure: true);

        throw result.IsLockedOut ? new AccountLockedException() : new InvalidCredentialsException();
    }

    private static Guid ReadTwoFactorResult(Microsoft.AspNetCore.Identity.SignInResult result, ApplicationUser user)
    {
        if (result.IsLockedOut)
        {
            throw new AccountLockedException();
        }

        return result.Succeeded ? user.Id : throw new InvalidTwoFactorCodeException();
    }

    private async Task<ApplicationUser> FindAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user ?? throw new UserNotFoundException();
    }
}
