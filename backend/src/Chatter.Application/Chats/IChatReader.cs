namespace Chatter.Application.Chats;

public interface IChatReader
{
    Task<IReadOnlyList<ChatSummaryDto>> ListAsync(Guid ownerId, CancellationToken cancellationToken);

    Task<ChatDetailDto> ReadAsync(Guid chatId, Guid ownerId, CancellationToken cancellationToken);
}
