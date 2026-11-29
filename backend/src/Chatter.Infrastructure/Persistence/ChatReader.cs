using Chatter.Application.Chats;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Infrastructure.Persistence;

public sealed class ChatReader : IChatReader
{
    private readonly ChatterDbContext _dbContext;

    public ChatReader(ChatterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<ChatSummaryDto>> ListAsync(Guid ownerId, CancellationToken cancellationToken)
    {
        return await _dbContext.Chats
            .AsNoTracking()
            .Where(chat => chat.CreatedByUserId == ownerId)
            .OrderByDescending(chat => chat.CreatedAtUtc)
            .Select(chat => new ChatSummaryDto(chat.Id, chat.Title, chat.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<ChatDetailDto> ReadAsync(Guid chatId, Guid ownerId, CancellationToken cancellationToken)
    {
        var chat = await _dbContext.Chats
            .AsNoTracking()
            .Where(candidate => candidate.Id == chatId && candidate.CreatedByUserId == ownerId)
            .Select(candidate => new
            {
                candidate.Id,
                candidate.Title,
                candidate.CreatedAtUtc,
                candidate.UseHistory,
                Messages = candidate.Messages
                    .OrderBy(message => message.CreatedAtUtc)
                    .Select(message => new MessageDto(message.Id, message.Role, message.Content, message.CreatedAtUtc))
                    .ToList(),
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (chat is null)
        {
            throw new ChatNotFoundException(chatId);
        }

        return new ChatDetailDto(chat.Id, chat.Title, chat.CreatedAtUtc, chat.UseHistory, chat.Messages);
    }
}
