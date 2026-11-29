using Chatter.Application.Chats;
using Chatter.Domain.Chats;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Infrastructure.Persistence;

public sealed class ChatRepository : IChatRepository
{
    private readonly ChatterDbContext _dbContext;

    public ChatRepository(ChatterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Chat chat, CancellationToken cancellationToken)
    {
        _dbContext.Chats.Add(chat);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<Chat> GetByIdAsync(Guid chatId, Guid ownerId, CancellationToken cancellationToken)
    {
        var chat = await _dbContext.Chats
            .Include(stored => stored.Messages)
            .FirstOrDefaultAsync(stored => stored.Id == chatId && stored.CreatedByUserId == ownerId, cancellationToken);

        return chat ?? throw new ChatNotFoundException(chatId);
    }

    public async Task SaveAsync(Chat chat, CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Chat chat, CancellationToken cancellationToken)
    {
        _dbContext.Chats.Remove(chat);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task EnsureExistsAsync(Guid chatId, Guid ownerId, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Chats
            .AnyAsync(chat => chat.Id == chatId && chat.CreatedByUserId == ownerId, cancellationToken);

        if (!exists)
        {
            throw new ChatNotFoundException(chatId);
        }
    }

    public async Task AdoptUnownedAsync(Guid ownerId, CancellationToken cancellationToken)
    {
        await _dbContext.Chats
            .Where(chat => chat.CreatedByUserId == Guid.Empty)
            .ExecuteUpdateAsync(setters => setters.SetProperty(chat => chat.CreatedByUserId, ownerId), cancellationToken);
    }
}
