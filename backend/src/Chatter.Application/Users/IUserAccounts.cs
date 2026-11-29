using Chatter.Domain.Users;

namespace Chatter.Application.Users;

public interface IUserAccounts
{
    Task<bool> AnyAsync(CancellationToken cancellationToken);

    Task<Guid> CreateAsync(string email, string password, UserRole role, CancellationToken cancellationToken);

    Task ChangePasswordAsync(
        Guid userId,
        string currentPassword,
        string newPassword,
        CancellationToken cancellationToken);

    Task<string> CreatePasswordResetTokenAsync(string email, CancellationToken cancellationToken);

    Task ResetPasswordAsync(string email, string token, string newPassword, CancellationToken cancellationToken);

    Task ChangeRoleAsync(Guid userId, UserRole role, CancellationToken cancellationToken);

    Task SetActiveAsync(Guid userId, bool isActive, CancellationToken cancellationToken);

    Task<int> CountActiveAdminsAsync(CancellationToken cancellationToken);
}
