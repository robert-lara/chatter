using Chatter.Domain.Chats;

namespace Chatter.Application.Chats;

public interface IChatRepository
{
    Task AddAsync(Chat chat, CancellationToken cancellationToken);

    Task<Chat> GetByIdAsync(Guid chatId, Guid ownerId, CancellationToken cancellationToken);

    Task SaveAsync(Chat chat, CancellationToken cancellationToken);

    Task DeleteAsync(Chat chat, CancellationToken cancellationToken);

    Task EnsureExistsAsync(Guid chatId, Guid ownerId, CancellationToken cancellationToken);

    Task AdoptUnownedAsync(Guid ownerId, CancellationToken cancellationToken);
}
