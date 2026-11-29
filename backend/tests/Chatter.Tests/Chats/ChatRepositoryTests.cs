using Chatter.Application.Chats;
using Chatter.Domain.Chats;
using Chatter.Infrastructure.Persistence;
using Chatter.Tests.Database;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Tests.Chats;

public sealed class ChatRepositoryTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private readonly DbContextOptions<ChatterDbContext> _options;

    public ChatRepositoryTests()
    {
        _options = new DbContextOptionsBuilder<ChatterDbContext>().UseSqlServer(_database.ConnectionString).Options;
        using var dbContext = new ChatterDbContext(_options);
        dbContext.Database.Migrate();
    }

    public void Dispose()
    {
        _database.Dispose();
    }

    [Fact]
    public async Task SaveAsync_MessagesAddedToLoadedChat_ArePersisted()
    {
        var ownerId = Guid.NewGuid();
        var chat = Chat.Create("Planning", ownerId, DateTime.UtcNow);
        using (var setupContext = new ChatterDbContext(_options))
        {
            await new ChatRepository(setupContext).AddAsync(chat, CancellationToken.None);
        }

        using (var writeContext = new ChatterDbContext(_options))
        {
            var repository = new ChatRepository(writeContext);
            var loaded = await repository.GetByIdAsync(chat.Id, ownerId, CancellationToken.None);
            loaded.AddMessage(MessageRole.User, "hello", DateTime.UtcNow);
            await repository.SaveAsync(loaded, CancellationToken.None);
            loaded.AddMessage(MessageRole.Assistant, "hi", DateTime.UtcNow);
            await repository.SaveAsync(loaded, CancellationToken.None);
        }

        using var readContext = new ChatterDbContext(_options);
        var reloaded = await new ChatRepository(readContext).GetByIdAsync(chat.Id, ownerId, CancellationToken.None);
        Assert.Equal(2, reloaded.Messages.Count);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownChat_ThrowsChatNotFoundException()
    {
        using var dbContext = new ChatterDbContext(_options);
        var repository = new ChatRepository(dbContext);

        await Assert.ThrowsAsync<ChatNotFoundException>(() => repository.GetByIdAsync(Guid.NewGuid(), Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task GetByIdAsync_ChatOwnedBySomeoneElse_ThrowsChatNotFoundException()
    {
        var chat = Chat.Create("Planning", Guid.NewGuid(), DateTime.UtcNow);
        using var dbContext = new ChatterDbContext(_options);
        var repository = new ChatRepository(dbContext);
        await repository.AddAsync(chat, CancellationToken.None);

        await Assert.ThrowsAsync<ChatNotFoundException>(
            () => repository.GetByIdAsync(chat.Id, Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task AdoptUnownedAsync_ChatWithoutOwner_BelongsToTheNewOwner()
    {
        var newOwnerId = Guid.NewGuid();
        var orphan = Chat.Create("Old chat", Guid.Empty, DateTime.UtcNow);
        using var dbContext = new ChatterDbContext(_options);
        var repository = new ChatRepository(dbContext);
        await repository.AddAsync(orphan, CancellationToken.None);

        await repository.AdoptUnownedAsync(newOwnerId, CancellationToken.None);

        using var readContext = new ChatterDbContext(_options);
        var adopted = await new ChatRepository(readContext).GetByIdAsync(orphan.Id, newOwnerId, CancellationToken.None);
        Assert.Equal(newOwnerId, adopted.CreatedByUserId);
    }

    [Fact]
    public async Task DeleteAsync_ChatWithMessagesAndFlow_RemovesAllOfIt()
    {
        var ownerId = Guid.NewGuid();
        var chat = Chat.Create("Planning", ownerId, DateTime.UtcNow);
        using (var setupContext = new ChatterDbContext(_options))
        {
            chat.AddMessage(MessageRole.User, "hello", DateTime.UtcNow);
            await new ChatRepository(setupContext).AddAsync(chat, CancellationToken.None);
            await new Chatter.Infrastructure.Persistence.FlowRepository(setupContext)
                .SaveAsync(Chatter.Domain.Flows.Flow.CreateDefault(chat.Id), CancellationToken.None);
        }

        using (var deleteContext = new ChatterDbContext(_options))
        {
            var repository = new ChatRepository(deleteContext);
            await repository.DeleteAsync(await repository.GetByIdAsync(chat.Id, ownerId, CancellationToken.None), CancellationToken.None);
        }

        using var checkContext = new ChatterDbContext(_options);
        Assert.Empty(checkContext.Chats);
        Assert.Empty(checkContext.Flows);
        Assert.Empty(checkContext.Set<Message>());
    }
}
