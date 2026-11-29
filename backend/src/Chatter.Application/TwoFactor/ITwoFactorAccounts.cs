namespace Chatter.Application.TwoFactor;

public interface ITwoFactorAccounts
{
    Task<TwoFactorSetupDto> BeginSetupAsync(Guid userId, CancellationToken cancellationToken);

    Task<IReadOnlyList<string>> EnableAsync(Guid userId, string code, CancellationToken cancellationToken);

    Task DisableAsync(Guid userId, string password, CancellationToken cancellationToken);

    Task<bool> IsEnabledAsync(Guid userId, CancellationToken cancellationToken);

    Task<int> CountRecoveryCodesAsync(Guid userId, CancellationToken cancellationToken);
}
