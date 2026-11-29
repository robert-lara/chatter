using Chatter.Application.Chats;
using Chatter.Domain.Chats;

namespace Chatter.Tests.Chats;

public sealed class InMemoryChatRepository : IChatRepository
{
    private readonly List<Chat> _added = new();

    public IReadOnlyList<Chat> Added => _added;

    public int SaveCount { get; private set; }

    public Task AddAsync(Chat chat, CancellationToken cancellationToken)
    {
        _added.Add(chat);
        return Task.CompletedTask;
    }

    public Task<Chat> GetByIdAsync(Guid chatId, Guid ownerId, CancellationToken cancellationToken)
    {
        var chat = _added.FirstOrDefault(added => added.Id == chatId && added.CreatedByUserId == ownerId);
        return chat is null ? throw new ChatNotFoundException(chatId) : Task.FromResult(chat);
    }

    public Task SaveAsync(Chat chat, CancellationToken cancellationToken)
    {
        SaveCount++;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Chat chat, CancellationToken cancellationToken)
    {
        _added.Remove(chat);
        return Task.CompletedTask;
    }

    public Task EnsureExistsAsync(Guid chatId, Guid ownerId, CancellationToken cancellationToken)
    {
        return _added.Any(added => added.Id == chatId && added.CreatedByUserId == ownerId)
            ? Task.CompletedTask
            : throw new ChatNotFoundException(chatId);
    }

    public Task AdoptUnownedAsync(Guid ownerId, CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}
