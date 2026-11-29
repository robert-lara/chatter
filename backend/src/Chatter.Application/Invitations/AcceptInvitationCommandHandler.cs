using Chatter.Application.Abstractions;
using Chatter.Application.Chats;
using Chatter.Application.Security;
using Chatter.Application.Users;
using Chatter.Domain.Users;

namespace Chatter.Application.Invitations;

public sealed class AcceptInvitationCommandHandler : ICommandHandler<AcceptInvitationCommand, UserDto>
{
    private readonly IInvitationRepository _invitationRepository;
    private readonly IInvitationTokens _invitationTokens;
    private readonly IUserAccounts _userAccounts;
    private readonly IUserReader _userReader;
    private readonly ISessionManager _sessionManager;
    private readonly IChatRepository _chatRepository;
    private readonly IAuditLog _auditLog;
    private readonly TimeProvider _timeProvider;

    public AcceptInvitationCommandHandler(
        IInvitationRepository invitationRepository,
        IInvitationTokens invitationTokens,
        IUserAccounts userAccounts,
        IUserReader userReader,
        ISessionManager sessionManager,
        IChatRepository chatRepository,
        IAuditLog auditLog,
        TimeProvider timeProvider)
    {
        _invitationRepository = invitationRepository;
        _invitationTokens = invitationTokens;
        _userAccounts = userAccounts;
        _userReader = userReader;
        _sessionManager = sessionManager;
        _chatRepository = chatRepository;
        _auditLog = auditLog;
        _timeProvider = timeProvider;
    }

    public async Task<UserDto> HandleAsync(AcceptInvitationCommand command, CancellationToken cancellationToken)
    {
        var nowUtc = _timeProvider.GetUtcNow().UtcDateTime;
        var invitation = await _invitationRepository.GetByTokenHashAsync(
            _invitationTokens.Hash(command.Token),
            cancellationToken);

        if (!invitation.IsUsable(nowUtc))
        {
            throw new InvitationNotUsableException();
        }

        var isFirstUser = !await _userAccounts.AnyAsync(cancellationToken);
        var userId = await _userAccounts.CreateAsync(invitation.Email, command.Password, invitation.Role, cancellationToken);
        invitation.Accept(nowUtc);
        await _invitationRepository.SaveAsync(invitation, cancellationToken);
        await AdoptExistingChatsAsync(isFirstUser, userId, cancellationToken);
        await _sessionManager.StartSessionAsync(userId, cancellationToken);

        var user = await _userReader.ReadAsync(userId, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.InvitationAccepted, user.Email, user.Email), cancellationToken);
        return user;
    }

    private async Task AdoptExistingChatsAsync(bool isFirstUser, Guid userId, CancellationToken cancellationToken)
    {
        if (isFirstUser)
        {
            await _chatRepository.AdoptUnownedAsync(userId, cancellationToken);
        }
    }
}
