using Chatter.Application.Abstractions;
using Chatter.Application.Flows;
using Chatter.Application.Security;
using Chatter.Domain.Chats;

namespace Chatter.Application.Chats;

public sealed class SendMessageCommandHandler : ICommandHandler<SendMessageCommand, SendMessageResult>
{
    private const int HistoryMessageCount = 10;

    private readonly IChatRepository _chatRepository;
    private readonly IFlowRepository _flowRepository;
    private readonly FlowRunner _flowRunner;
    private readonly ICurrentUser _currentUser;
    private readonly TimeProvider _timeProvider;

    public SendMessageCommandHandler(
        IChatRepository chatRepository,
        IFlowRepository flowRepository,
        FlowRunner flowRunner,
        ICurrentUser currentUser,
        TimeProvider timeProvider)
    {
        _chatRepository = chatRepository;
        _flowRepository = flowRepository;
        _flowRunner = flowRunner;
        _currentUser = currentUser;
        _timeProvider = timeProvider;
    }

    public async Task<SendMessageResult> HandleAsync(SendMessageCommand command, CancellationToken cancellationToken)
    {
        var chat = await _chatRepository.GetByIdAsync(command.ChatId, _currentUser.Id, cancellationToken);
        var flow = await _flowRepository.GetByChatIdAsync(chat.Id, cancellationToken);
        var reply = await _flowRunner.RunAsync(flow, command.Content, RecentHistory(chat), cancellationToken);

        var userMessage = chat.AddMessage(MessageRole.User, command.Content, Now());
        var replyMessage = chat.AddMessage(MessageRole.Assistant, reply, Now());
        await _chatRepository.SaveAsync(chat, cancellationToken);

        return new SendMessageResult(ToDto(userMessage), ToDto(replyMessage));
    }

    private static IReadOnlyList<ConversationTurn> RecentHistory(Chat chat)
    {
        if (!chat.UseHistory)
        {
            return [];
        }

        return chat.Messages
            .OrderBy(message => message.CreatedAtUtc)
            .TakeLast(HistoryMessageCount)
            .Select(message => new ConversationTurn(message.Role, message.Content))
            .ToList();
    }

    private DateTime Now()
    {
        return _timeProvider.GetUtcNow().UtcDateTime;
    }

    private static MessageDto ToDto(Message message)
    {
        return new MessageDto(message.Id, message.Role, message.Content, message.CreatedAtUtc);
    }
}
