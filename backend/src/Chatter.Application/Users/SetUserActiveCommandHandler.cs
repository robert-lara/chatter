using Chatter.Application.Abstractions;
using Chatter.Application.Security;
using Chatter.Domain.Users;

namespace Chatter.Application.Users;

public sealed class SetUserActiveCommandHandler : ICommandHandler<SetUserActiveCommand, Unit>
{
    private readonly IUserAccounts _userAccounts;
    private readonly IUserReader _userReader;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _auditLog;

    public SetUserActiveCommandHandler(
        IUserAccounts userAccounts,
        IUserReader userReader,
        ICurrentUser currentUser,
        IAuditLog auditLog)
    {
        _userAccounts = userAccounts;
        _userReader = userReader;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    public async Task<Unit> HandleAsync(SetUserActiveCommand command, CancellationToken cancellationToken)
    {
        var user = await _userReader.ReadAsync(command.UserId, cancellationToken);

        if (await WouldRemoveLastAdministratorAsync(user, command.IsActive, cancellationToken))
        {
            throw new LastAdministratorException();
        }

        await _userAccounts.SetActiveAsync(command.UserId, command.IsActive, cancellationToken);
        var action = command.IsActive ? AuditAction.UserActivated : AuditAction.UserDeactivated;
        await _auditLog.RecordAsync(new AuditEvent(action, _currentUser.Email, user.Email), cancellationToken);
        return default;
    }

    private async Task<bool> WouldRemoveLastAdministratorAsync(
        UserDto user,
        bool willBeActive,
        CancellationToken cancellationToken)
    {
        var isDeactivatingActiveAdministrator = user.Role == UserRole.Admin && user.IsActive && !willBeActive;

        return isDeactivatingActiveAdministrator && await _userAccounts.CountActiveAdminsAsync(cancellationToken) <= 1;
    }
}
