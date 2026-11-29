using Chatter.Application.Abstractions;
using Chatter.Application.Security;
using Chatter.Application.Users;

namespace Chatter.Application.TwoFactor;

public sealed class EnableTwoFactorCommandHandler : ICommandHandler<EnableTwoFactorCommand, RecoveryCodesDto>
{
    private readonly ITwoFactorAccounts _twoFactorAccounts;
    private readonly ISessionManager _sessionManager;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _auditLog;

    public EnableTwoFactorCommandHandler(
        ITwoFactorAccounts twoFactorAccounts,
        ISessionManager sessionManager,
        ICurrentUser currentUser,
        IAuditLog auditLog)
    {
        _twoFactorAccounts = twoFactorAccounts;
        _sessionManager = sessionManager;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    public async Task<RecoveryCodesDto> HandleAsync(EnableTwoFactorCommand command, CancellationToken cancellationToken)
    {
        var codes = await _twoFactorAccounts.EnableAsync(_currentUser.Id, command.Code, cancellationToken);
        await _sessionManager.StartVerifiedSessionAsync(_currentUser.Id, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.TwoFactorEnabled, _currentUser.Email, _currentUser.Email), cancellationToken);
        return new RecoveryCodesDto(codes);
    }
}
