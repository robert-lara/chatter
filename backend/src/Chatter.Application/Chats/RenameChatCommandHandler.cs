using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Chats;

public sealed class RenameChatCommandHandler : ICommandHandler<RenameChatCommand, Unit>
{
    private readonly IChatRepository _chatRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _auditLog;

    public RenameChatCommandHandler(IChatRepository chatRepository, ICurrentUser currentUser, IAuditLog auditLog)
    {
        _chatRepository = chatRepository;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    public async Task<Unit> HandleAsync(RenameChatCommand command, CancellationToken cancellationToken)
    {
        var chat = await _chatRepository.GetByIdAsync(command.ChatId, _currentUser.Id, cancellationToken);

        chat.Rename(command.Title);
        await _chatRepository.SaveAsync(chat, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.ChatRenamed, _currentUser.Email, chat.Title), cancellationToken);
        return default;
    }
}
