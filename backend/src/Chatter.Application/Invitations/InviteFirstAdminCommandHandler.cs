using Chatter.Application.Abstractions;
using Chatter.Application.Email;
using Chatter.Application.Links;
using Chatter.Application.Users;
using Chatter.Domain.Users;

namespace Chatter.Application.Invitations;

public sealed class InviteFirstAdminCommandHandler : ICommandHandler<InviteFirstAdminCommand, Unit>
{
    private readonly IUserAccounts _userAccounts;
    private readonly IInvitationRepository _invitationRepository;
    private readonly IInvitationTokens _invitationTokens;
    private readonly IEmailSender _emailSender;
    private readonly PublicLinks _publicLinks;
    private readonly TimeProvider _timeProvider;

    public InviteFirstAdminCommandHandler(
        IUserAccounts userAccounts,
        IInvitationRepository invitationRepository,
        IInvitationTokens invitationTokens,
        IEmailSender emailSender,
        PublicLinks publicLinks,
        TimeProvider timeProvider)
    {
        _userAccounts = userAccounts;
        _invitationRepository = invitationRepository;
        _invitationTokens = invitationTokens;
        _emailSender = emailSender;
        _publicLinks = publicLinks;
        _timeProvider = timeProvider;
    }

    public async Task<Unit> HandleAsync(InviteFirstAdminCommand command, CancellationToken cancellationToken)
    {
        if (await _userAccounts.AnyAsync(cancellationToken))
        {
            return default;
        }

        var token = _invitationTokens.Create();
        var invitation = Invitation.Create(
            command.Email,
            _invitationTokens.Hash(token),
            UserRole.Admin,
            Guid.Empty,
            _timeProvider.GetUtcNow().UtcDateTime);

        await _invitationRepository.AddAsync(invitation, cancellationToken);
        await _emailSender.SendAsync(InvitationEmail.Create(invitation.Email, _publicLinks.Invitation(token)), cancellationToken);
        return default;
    }
}
