using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Chats;

public sealed class ChangeChatHistoryCommandHandler : ICommandHandler<ChangeChatHistoryCommand, Unit>
{
    private readonly IChatRepository _chatRepository;
    private readonly ICurrentUser _currentUser;

    public ChangeChatHistoryCommandHandler(IChatRepository chatRepository, ICurrentUser currentUser)
    {
        _chatRepository = chatRepository;
        _currentUser = currentUser;
    }

    public async Task<Unit> HandleAsync(ChangeChatHistoryCommand command, CancellationToken cancellationToken)
    {
        var chat = await _chatRepository.GetByIdAsync(command.ChatId, _currentUser.Id, cancellationToken);

        chat.ChangeHistoryUse(command.UseHistory);
        await _chatRepository.SaveAsync(chat, cancellationToken);
        return default;
    }
}
