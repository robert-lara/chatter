using Chatter.Application.Chats;
using Chatter.Application.Flows;
using Chatter.Domain.Chats;
using Chatter.Domain.Flows;
using Chatter.Tests.Chats;
using Chatter.Tests.Security;

namespace Chatter.Tests.Flows;

public sealed class GetFlowQueryHandlerTests
{
    private readonly InMemoryChatRepository _chatRepository = new();
    private readonly InMemoryFlowRepository _flowRepository = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly GetFlowQueryHandler _handler;

    public GetFlowQueryHandlerTests()
    {
        _handler = new GetFlowQueryHandler(_chatRepository, _flowRepository, _currentUser);
    }

    [Fact]
    public async Task HandleAsync_ChatWithoutStoredFlow_ReturnsDefaultFlow()
    {
        var chat = Chat.Create("Planning", _currentUser.Id, DateTime.UtcNow);
        await _chatRepository.AddAsync(chat, CancellationToken.None);

        var flow = await _handler.HandleAsync(new GetFlowQuery(chat.Id), CancellationToken.None);

        Assert.Equal(2, flow.Nodes.Count);
        Assert.Single(flow.Edges);
    }

    [Fact]
    public async Task HandleAsync_UnknownChat_ThrowsChatNotFoundException()
    {
        await Assert.ThrowsAsync<ChatNotFoundException>(
            () => _handler.HandleAsync(new GetFlowQuery(Guid.NewGuid()), CancellationToken.None));
    }

    [Fact]
    public async Task HandleAsync_ChatOfAnotherUser_ThrowsChatNotFoundException()
    {
        var chat = Chat.Create("Private", Guid.NewGuid(), DateTime.UtcNow);
        await _chatRepository.AddAsync(chat, CancellationToken.None);

        await Assert.ThrowsAsync<ChatNotFoundException>(
            () => _handler.HandleAsync(new GetFlowQuery(chat.Id), CancellationToken.None));
    }
}
