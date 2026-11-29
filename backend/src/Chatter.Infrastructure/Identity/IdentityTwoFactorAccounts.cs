using Chatter.Application.TwoFactor;
using Chatter.Application.Users;
using Chatter.Application.Validation;
using Microsoft.AspNetCore.Identity;

namespace Chatter.Infrastructure.Identity;

public sealed class IdentityTwoFactorAccounts : ITwoFactorAccounts
{
    private const string Issuer = "Chatter";
    private const string CodeField = "Code";
    private const string PasswordField = "Password";
    private const int RecoveryCodeCount = 10;
    private const int KeyGroupSize = 4;

    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityTwoFactorAccounts(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<TwoFactorSetupDto> BeginSetupAsync(Guid userId, CancellationToken cancellationToken)
    {
        var user = await FindAsync(userId);

        if (user.TwoFactorEnabled)
        {
            throw Failure(CodeField, "Two-factor sign-in is already on.");
        }

        (await _userManager.ResetAuthenticatorKeyAsync(user)).ThrowIfFailed(CodeField);
        var key = (await _userManager.GetAuthenticatorKeyAsync(user))!.ToUpperInvariant();
        var label = $"{Uri.EscapeDataString(Issuer)}:{Uri.EscapeDataString(user.Email!)}";

        return new TwoFactorSetupDto(
            string.Join(' ', key.Chunk(KeyGroupSize).Select(group => new string(group))),
            $"otpauth://totp/{label}?secret={key}&issuer={Uri.EscapeDataString(Issuer)}&digits=6");
    }

    public async Task<IReadOnlyList<string>> EnableAsync(Guid userId, string code, CancellationToken cancellationToken)
    {
        var user = await FindAsync(userId);
        var cleaned = code.Replace(" ", string.Empty).Replace("-", string.Empty);
        var provider = _userManager.Options.Tokens.AuthenticatorTokenProvider;

        if (!await _userManager.VerifyTwoFactorTokenAsync(user, provider, cleaned))
        {
            throw Failure(CodeField, "That code is not right. Check the clock on your phone and try again.");
        }

        (await _userManager.SetTwoFactorEnabledAsync(user, true)).ThrowIfFailed(CodeField);
        var codes = await _userManager.GenerateNewTwoFactorRecoveryCodesAsync(user, RecoveryCodeCount);
        return codes!.ToList();
    }

    public async Task DisableAsync(Guid userId, string password, CancellationToken cancellationToken)
    {
        var user = await FindAsync(userId);

        if (!await _userManager.CheckPasswordAsync(user, password))
        {
            throw Failure(PasswordField, "The password is wrong.");
        }

        (await _userManager.SetTwoFactorEnabledAsync(user, false)).ThrowIfFailed(PasswordField);
        (await _userManager.ResetAuthenticatorKeyAsync(user)).ThrowIfFailed(PasswordField);
    }

    public async Task<bool> IsEnabledAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _userManager.GetTwoFactorEnabledAsync(await FindAsync(userId));
    }

    public async Task<int> CountRecoveryCodesAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await _userManager.CountRecoveryCodesAsync(await FindAsync(userId));
    }

    private static ValidationFailedException Failure(string field, string message)
    {
        return new ValidationFailedException([new ValidationError(field, message)]);
    }

    private async Task<ApplicationUser> FindAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user ?? throw new UserNotFoundException();
    }
}
