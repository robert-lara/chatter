using Chatter.Application.Abstractions;
using Chatter.Application.Email;
using Chatter.Application.Links;
using Chatter.Application.Security;

namespace Chatter.Application.Users;

public sealed class RequestPasswordResetCommandHandler : ICommandHandler<RequestPasswordResetCommand, Unit>
{
    private readonly IUserAccounts _userAccounts;
    private readonly IEmailSender _emailSender;
    private readonly PublicLinks _publicLinks;
    private readonly IAuditLog _auditLog;

    public RequestPasswordResetCommandHandler(
        IUserAccounts userAccounts,
        IEmailSender emailSender,
        PublicLinks publicLinks,
        IAuditLog auditLog)
    {
        _userAccounts = userAccounts;
        _emailSender = emailSender;
        _publicLinks = publicLinks;
        _auditLog = auditLog;
    }

    public async Task<Unit> HandleAsync(RequestPasswordResetCommand command, CancellationToken cancellationToken)
    {
        var email = command.Email.Trim();

        try
        {
            var token = await _userAccounts.CreatePasswordResetTokenAsync(email, cancellationToken);
            await _emailSender.SendAsync(PasswordResetEmail.Create(email, _publicLinks.PasswordReset(email, token)), cancellationToken);
            await _auditLog.RecordAsync(new AuditEvent(AuditAction.PasswordResetRequested, email, email), cancellationToken);
        }
        catch (UserNotFoundException)
        {
            return default;
        }

        return default;
    }
}
