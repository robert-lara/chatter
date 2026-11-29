using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Chats;

public sealed class GetChatByIdQueryHandler : IQueryHandler<GetChatByIdQuery, ChatDetailDto>
{
    private readonly IChatReader _chatReader;
    private readonly ICurrentUser _currentUser;

    public GetChatByIdQueryHandler(IChatReader chatReader, ICurrentUser currentUser)
    {
        _chatReader = chatReader;
        _currentUser = currentUser;
    }

    public Task<ChatDetailDto> HandleAsync(GetChatByIdQuery query, CancellationToken cancellationToken)
    {
        return _chatReader.ReadAsync(query.ChatId, _currentUser.Id, cancellationToken);
    }
}
