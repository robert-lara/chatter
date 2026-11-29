using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Users;

public sealed class ResetPasswordCommandHandler : ICommandHandler<ResetPasswordCommand, Unit>
{
    private readonly IUserAccounts _userAccounts;
    private readonly IAuditLog _auditLog;

    public ResetPasswordCommandHandler(IUserAccounts userAccounts, IAuditLog auditLog)
    {
        _userAccounts = userAccounts;
        _auditLog = auditLog;
    }

    public async Task<Unit> HandleAsync(ResetPasswordCommand command, CancellationToken cancellationToken)
    {
        await _userAccounts.ResetPasswordAsync(command.Email, command.Token, command.NewPassword, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.PasswordReset, command.Email, command.Email), cancellationToken);
        return default;
    }
}
