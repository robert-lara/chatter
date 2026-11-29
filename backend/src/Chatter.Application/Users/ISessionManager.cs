namespace Chatter.Application.Users;

public interface ISessionManager
{
    Task<SignInOutcome> SignInAsync(string email, string password, CancellationToken cancellationToken);

    Task<Guid> CompleteTwoFactorSignInAsync(string code, CancellationToken cancellationToken);

    Task<Guid> CompleteRecoveryCodeSignInAsync(string code, CancellationToken cancellationToken);

    Task StartSessionAsync(Guid userId, CancellationToken cancellationToken);

    Task StartVerifiedSessionAsync(Guid userId, CancellationToken cancellationToken);

    Task RefreshSessionAsync(Guid userId, CancellationToken cancellationToken);

    Task SignOutAsync(CancellationToken cancellationToken);
}
