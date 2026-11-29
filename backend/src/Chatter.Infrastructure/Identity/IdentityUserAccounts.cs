using Chatter.Application.Users;
using Chatter.Application.Validation;
using Chatter.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Infrastructure.Identity;

public sealed class IdentityUserAccounts : IUserAccounts
{
    private const string NewPasswordField = "NewPassword";
    private const string PasswordField = "Password";
    private const string TokenField = "Token";
    private const string InvalidLinkMessage = "This link is invalid or has expired.";

    private readonly UserManager<ApplicationUser> _userManager;
    private readonly TimeProvider _timeProvider;

    public IdentityUserAccounts(UserManager<ApplicationUser> userManager, TimeProvider timeProvider)
    {
        _userManager = userManager;
        _timeProvider = timeProvider;
    }

    public Task<bool> AnyAsync(CancellationToken cancellationToken)
    {
        return _userManager.Users.AnyAsync(cancellationToken);
    }

    public async Task<Guid> CreateAsync(
        string email,
        string password,
        UserRole role,
        CancellationToken cancellationToken)
    {
        var trimmedEmail = email.Trim();
        var user = new ApplicationUser
        {
            Id = Guid.NewGuid(),
            UserName = trimmedEmail,
            Email = trimmedEmail,
            CreatedAtUtc = _timeProvider.GetUtcNow().UtcDateTime,
        };

        (await _userManager.CreateAsync(user, password)).ThrowIfFailed(PasswordField);
        (await _userManager.AddToRoleAsync(user, role.ToString())).ThrowIfFailed(PasswordField);
        return user.Id;
    }

    public async Task ChangePasswordAsync(
        Guid userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken)
    {
        var user = await FindAsync(userId);
        (await _userManager.ChangePasswordAsync(user, currentPassword, newPassword)).ThrowIfFailed(NewPasswordField);
    }

    public async Task<string> CreatePasswordResetTokenAsync(string email, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null || !user.IsActive)
        {
            throw new UserNotFoundException();
        }

        return await _userManager.GeneratePasswordResetTokenAsync(user);
    }

    public async Task ResetPasswordAsync(
        string email,
        string token,
        string newPassword,
        CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null || !user.IsActive)
        {
            throw new ValidationFailedException([new ValidationError(TokenField, InvalidLinkMessage)]);
        }

        (await _userManager.ResetPasswordAsync(user, token, newPassword)).ThrowIfFailed(NewPasswordField);
        (await _userManager.SetLockoutEndDateAsync(user, null)).ThrowIfFailed(NewPasswordField);
        (await _userManager.ResetAccessFailedCountAsync(user)).ThrowIfFailed(NewPasswordField);
    }

    public async Task ChangeRoleAsync(Guid userId, UserRole role, CancellationToken cancellationToken)
    {
        var user = await FindAsync(userId);
        var currentRoles = await _userManager.GetRolesAsync(user);

        (await _userManager.RemoveFromRolesAsync(user, currentRoles)).ThrowIfFailed(PasswordField);
        (await _userManager.AddToRoleAsync(user, role.ToString())).ThrowIfFailed(PasswordField);
        (await _userManager.UpdateSecurityStampAsync(user)).ThrowIfFailed(PasswordField);
    }

    public async Task SetActiveAsync(Guid userId, bool isActive, CancellationToken cancellationToken)
    {
        var user = await FindAsync(userId);
        user.IsActive = isActive;

        (await _userManager.UpdateAsync(user)).ThrowIfFailed(PasswordField);
        (await _userManager.UpdateSecurityStampAsync(user)).ThrowIfFailed(PasswordField);
    }

    public async Task<int> CountActiveAdminsAsync(CancellationToken cancellationToken)
    {
        var admins = await _userManager.GetUsersInRoleAsync(nameof(UserRole.Admin));
        return admins.Count(admin => admin.IsActive);
    }

    private async Task<ApplicationUser> FindAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user ?? throw new UserNotFoundException();
    }
}
