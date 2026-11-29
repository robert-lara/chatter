using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Users;

public sealed class LoginCommandHandler : ICommandHandler<LoginCommand, LoginResultDto>
{
    private readonly ISessionManager _sessionManager;
    private readonly IUserReader _userReader;
    private readonly IAuditLog _auditLog;

    public LoginCommandHandler(ISessionManager sessionManager, IUserReader userReader, IAuditLog auditLog)
    {
        _sessionManager = sessionManager;
        _userReader = userReader;
        _auditLog = auditLog;
    }

    public async Task<LoginResultDto> HandleAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        var outcome = await SignInAsync(command, cancellationToken);
        var user = await _userReader.ReadAsync(outcome.UserId, cancellationToken);

        if (!outcome.RequiresTwoFactor)
        {
            await _auditLog.RecordAsync(new AuditEvent(AuditAction.LoginSucceeded, user.Email, user.Email), cancellationToken);
        }

        return new LoginResultDto(user, outcome.RequiresTwoFactor);
    }

    private async Task<SignInOutcome> SignInAsync(LoginCommand command, CancellationToken cancellationToken)
    {
        try
        {
            return await _sessionManager.SignInAsync(command.Email, command.Password, cancellationToken);
        }
        catch (InvalidCredentialsException)
        {
            await _auditLog.RecordAsync(new AuditEvent(AuditAction.LoginFailed, command.Email, command.Email), cancellationToken);
            throw;
        }
        catch (AccountLockedException)
        {
            await _auditLog.RecordAsync(new AuditEvent(AuditAction.AccountLocked, command.Email, command.Email), cancellationToken);
            throw;
        }
    }
}
