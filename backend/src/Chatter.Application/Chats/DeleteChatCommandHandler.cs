using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Chats;

public sealed class DeleteChatCommandHandler : ICommandHandler<DeleteChatCommand, Unit>
{
    private readonly IChatRepository _chatRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _auditLog;

    public DeleteChatCommandHandler(IChatRepository chatRepository, ICurrentUser currentUser, IAuditLog auditLog)
    {
        _chatRepository = chatRepository;
        _currentUser = currentUser;
        _auditLog = auditLog;
    }

    public async Task<Unit> HandleAsync(DeleteChatCommand command, CancellationToken cancellationToken)
    {
        var chat = await _chatRepository.GetByIdAsync(command.ChatId, _currentUser.Id, cancellationToken);

        await _chatRepository.DeleteAsync(chat, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.ChatDeleted, _currentUser.Email, chat.Title), cancellationToken);
        return default;
    }
}
