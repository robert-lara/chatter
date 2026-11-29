using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Users;

public sealed class ChangeOwnPasswordCommandHandler : ICommandHandler<ChangeOwnPasswordCommand, Unit>
{
    private readonly IUserAccounts _userAccounts;
    private readonly ISessionManager _sessionManager;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _auditLog;

    public ChangeOwnPasswordCommandHandler(
        IUserAccounts userAccounts,
        ISessionManager sessionManager,
        ICurrentUser currentUser,
        IAuditLog auditLog)
    {
        _userAccounts = userAccounts;
        _sessionManager = sessionManager;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    public async Task<Unit> HandleAsync(ChangeOwnPasswordCommand command, CancellationToken cancellationToken)
    {
        await _userAccounts.ChangePasswordAsync(
            _currentUser.Id,
            command.CurrentPassword,
            command.NewPassword,
            cancellationToken);
        await _sessionManager.RefreshSessionAsync(_currentUser.Id, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.PasswordChanged, _currentUser.Email, _currentUser.Email), cancellationToken);
        return default;
    }
}
