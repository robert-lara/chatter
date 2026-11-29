using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Chats;

public sealed class ListChatsQueryHandler : IQueryHandler<ListChatsQuery, IReadOnlyList<ChatSummaryDto>>
{
    private readonly IChatReader _chatReader;
    private readonly ICurrentUser _currentUser;

    public ListChatsQueryHandler(IChatReader chatReader, ICurrentUser currentUser)
    {
        _chatReader = chatReader;
        _currentUser = currentUser;
    }

    public Task<IReadOnlyList<ChatSummaryDto>> HandleAsync(ListChatsQuery query, CancellationToken cancellationToken)
    {
        return _chatReader.ListAsync(_currentUser.Id, cancellationToken);
    }
}
