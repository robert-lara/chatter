using Chatter.Application.Abstractions;
using Chatter.Application.Security;
using Chatter.Domain.Chats;

namespace Chatter.Application.Chats;

public sealed class CreateChatCommandHandler : ICommandHandler<CreateChatCommand, Guid>
{
    private readonly IChatRepository _chatRepository;
    private readonly ICurrentUser _currentUser;
    private readonly IAuditLog _auditLog;
    private readonly TimeProvider _timeProvider;

    public CreateChatCommandHandler(
        IChatRepository chatRepository,
        ICurrentUser currentUser,
        IAuditLog auditLog,
        TimeProvider timeProvider)
    {
        _chatRepository = chatRepository;
        _currentUser = currentUser;
        _auditLog = auditLog;
        _timeProvider = timeProvider;
    }

    public async Task<Guid> HandleAsync(CreateChatCommand command, CancellationToken cancellationToken)
    {
        var chat = Chat.Create(command.Title, _currentUser.Id, _timeProvider.GetUtcNow().UtcDateTime);

        await _chatRepository.AddAsync(chat, cancellationToken);
        await _auditLog.RecordAsync(new AuditEvent(AuditAction.ChatCreated, _currentUser.Email, chat.Title), cancellationToken);
        return chat.Id;
    }
}
