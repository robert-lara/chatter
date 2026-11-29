using Chatter.Application.Abstractions;
using Chatter.Application.Security;
using Chatter.Domain.Users;

namespace Chatter.Application.Users;

public sealed class ChangeUserRoleCommandHandler : ICommandHandler<ChangeUserRoleCommand, Unit>
{
    private readonly IUserAccounts _userAccounts;
    private readonly IUserReader _userReader;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _auditLog;

    public ChangeUserRoleCommandHandler(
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

    public async Task<Unit> HandleAsync(ChangeUserRoleCommand command, CancellationToken cancellationToken)
    {
        var user = await _userReader.ReadAsync(command.UserId, cancellationToken);

        if (await WouldRemoveLastAdministratorAsync(user, command.Role, cancellationToken))
        {
            throw new LastAdministratorException();
        }

        await _userAccounts.ChangeRoleAsync(command.UserId, command.Role, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.RoleChanged, _currentUser.Email, $"{user.Email}:{command.Role}"), cancellationToken);
        return default;
    }

    private async Task<bool> WouldRemoveLastAdministratorAsync(
        UserDto user,
        UserRole newRole,
        CancellationToken cancellationToken)
    {
        var isDemotingActiveAdministrator = user.Role == UserRole.Admin && user.IsActive && newRole != UserRole.Admin;

        return isDemotingActiveAdministrator && await _userAccounts.CountActiveAdminsAsync(cancellationToken) <= 1;
    }
}
