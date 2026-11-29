using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Users;

public sealed class CompleteTwoFactorLoginCommandHandler : ICommandHandler<CompleteTwoFactorLoginCommand, UserDto>
{
    private readonly ISessionManager _sessionManager;
    private readonly IUserReader _userReader;
    private readonly IAuditLog _auditLog;

    public CompleteTwoFactorLoginCommandHandler(ISessionManager sessionManager, IUserReader userReader, IAuditLog auditLog)
    {
        _sessionManager = sessionManager;
        _userReader = userReader;
        _auditLog = auditLog;
    }

    public async Task<UserDto> HandleAsync(CompleteTwoFactorLoginCommand command, CancellationToken cancellationToken)
    {
        var userId = await _sessionManager.CompleteTwoFactorSignInAsync(command.Code, cancellationToken);
        var user = await _userReader.ReadAsync(userId, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.LoginSucceeded, user.Email, user.Email), cancellationToken);
        return user;
    }
}
