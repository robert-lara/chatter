using Chatter.Application.Abstractions;
using Chatter.Application.Email;
using Chatter.Application.Links;
using Chatter.Application.Security;
using Chatter.Domain.Users;

namespace Chatter.Application.Invitations;

public sealed class CreateInvitationCommandHandler : ICommandHandler<CreateInvitationCommand, InvitationLinkDto>
{
    private readonly IInvitationRepository _invitationRepository;
    private readonly IInvitationTokens _invitationTokens;
    private readonly ICurrentUser _currentUser;
    private readonly IEmailSender _emailSender;
    private readonly PublicLinks _publicLinks;
    private readonly IAuditLog _auditLog;
    private readonly TimeProvider _timeProvider;

    public CreateInvitationCommandHandler(
        IInvitationRepository invitationRepository,
        IInvitationTokens invitationTokens,
        ICurrentUser currentUser,
        IEmailSender emailSender,
        PublicLinks publicLinks,
        IAuditLog auditLog,
        TimeProvider timeProvider)
    {
        _invitationRepository = invitationRepository;
        _invitationTokens = invitationTokens;
        _currentUser = currentUser;
        _emailSender = emailSender;
        _publicLinks = publicLinks;
        _auditLog = auditLog;
        _timeProvider = timeProvider;
    }

    public async Task<InvitationLinkDto> HandleAsync(
        CreateInvitationCommand command,
        CancellationToken cancellationToken)
    {
        var token = _invitationTokens.Create();
        var invitation = Invitation.Create(
            command.Email,
            _invitationTokens.Hash(token),
            command.Role,
            _currentUser.Id,
            _timeProvider.GetUtcNow().UtcDateTime);

        await _invitationRepository.AddAsync(invitation, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.InvitationCreated, _currentUser.Email, invitation.Email), cancellationToken);
        await _emailSender.SendAsync(InvitationEmail.Create(invitation.Email, _publicLinks.Invitation(token)), cancellationToken);
        return new InvitationLinkDto(token, invitation.ExpiresAtUtc);
    }
}
