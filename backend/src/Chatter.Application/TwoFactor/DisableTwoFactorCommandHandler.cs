using Chatter.Application.Abstractions;
using Chatter.Application.Security;
using Chatter.Application.Users;

namespace Chatter.Application.TwoFactor;

public sealed class DisableTwoFactorCommandHandler : ICommandHandler<DisableTwoFactorCommand, Unit>
{
    private readonly ITwoFactorAccounts _twoFactorAccounts;
    private readonly ISessionManager _sessionManager;
    private readonly ICurrentUser _currentUser;
    private readonly SecurityPolicy _securityPolicy;
    private readonly IAuditLog _auditLog;

    public DisableTwoFactorCommandHandler(
        ITwoFactorAccounts twoFactorAccounts,
        ISessionManager sessionManager,
        ICurrentUser currentUser,
        SecurityPolicy securityPolicy,
        IAuditLog auditLog)
    {
        _twoFactorAccounts = twoFactorAccounts;
        _sessionManager = sessionManager;
        _currentUser = currentUser;
        _securityPolicy = securityPolicy;
        _auditLog = auditLog;
    }

    public async Task<Unit> HandleAsync(DisableTwoFactorCommand command, CancellationToken cancellationToken)
    {
        if (_securityPolicy.RequireTwoFactor)
        {
            throw new TwoFactorRequiredException();
        }

        await _twoFactorAccounts.DisableAsync(_currentUser.Id, command.Password, cancellationToken);
        await _sessionManager.StartSessionAsync(_currentUser.Id, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.TwoFactorDisabled, _currentUser.Email, _currentUser.Email), cancellationToken);
        return default;
    }
}
