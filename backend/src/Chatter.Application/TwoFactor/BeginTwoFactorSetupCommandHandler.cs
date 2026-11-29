using Chatter.Application.Abstractions;
using Chatter.Application.Security;
using Chatter.Application.Users;

namespace Chatter.Application.TwoFactor;

public sealed class BeginTwoFactorSetupCommandHandler : ICommandHandler<BeginTwoFactorSetupCommand, TwoFactorSetupDto>
{
    private readonly ITwoFactorAccounts _twoFactorAccounts;
    private readonly ISessionManager _sessionManager;
    private readonly ICurrentUser _currentUser;

    public BeginTwoFactorSetupCommandHandler(
        ITwoFactorAccounts twoFactorAccounts,
        ISessionManager sessionManager,
        ICurrentUser currentUser)
    {
        _twoFactorAccounts = twoFactorAccounts;
        _sessionManager = sessionManager;
        _currentUser = currentUser;
    }

    public async Task<TwoFactorSetupDto> HandleAsync(
        BeginTwoFactorSetupCommand command,
        CancellationToken cancellationToken)
    {
        var setup = await _twoFactorAccounts.BeginSetupAsync(_currentUser.Id, cancellationToken);
        await _sessionManager.RefreshSessionAsync(_currentUser.Id, cancellationToken);
        return setup;
    }
}
