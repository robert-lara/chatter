using Chatter.Application.Chats;
using Chatter.Application.Flows;
using Chatter.Domain.Chats;
using Chatter.Domain.Flows;
using Chatter.Application.Security;
using Chatter.Tests.Chats;
using Chatter.Tests.Security;

namespace Chatter.Tests.Flows;

public sealed class SaveFlowCommandHandlerTests
{
    private readonly InMemoryChatRepository _chatRepository = new();
    private readonly InMemoryFlowRepository _flowRepository = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly RecordingAuditLog _auditLog = new();
    private readonly SaveFlowCommandHandler _handler;

    public SaveFlowCommandHandlerTests()
    {
        _handler = new SaveFlowCommandHandler(_chatRepository, _flowRepository, _currentUser, _auditLog);
    }

    [Fact]
    public async Task HandleAsync_ValidChain_StoresFlowWithPositions()
    {
        var chat = await AddChatAsync();
        var inputId = Guid.NewGuid();
        var promptId = Guid.NewGuid();
        var outputId = Guid.NewGuid();
        var command = new SaveFlowCommand(chat.Id, 0,
            [
                new SaveFlowNode(inputId, NodeKind.Input, string.Empty, 1, 2, [], EvaluatorKind.Anthropic),
                new SaveFlowNode(promptId, NodeKind.RunPrompt, "Answer", 3, 4, [], EvaluatorKind.Anthropic),
                new SaveFlowNode(outputId, NodeKind.Output, string.Empty, 5, 6, [], EvaluatorKind.Anthropic),
            ],
            [new SaveFlowEdge(inputId, promptId, null), new SaveFlowEdge(promptId, outputId, null)]);

        await _handler.HandleAsync(command, CancellationToken.None);

        var stored = await _flowRepository.GetByChatIdAsync(chat.Id, CancellationToken.None);
        var ordered = stored.InExecutionOrder();
        Assert.Equal(new[] { inputId, promptId, outputId }, ordered.Select(node => node.Id));
        Assert.Equal(3, ordered[1].X);
        Assert.Equal(4, ordered[1].Y);
    }

    [Fact]
    public async Task HandleAsync_BrokenChain_ThrowsInvalidFlowException()
    {
        var chat = await AddChatAsync();
        var command = new SaveFlowCommand(chat.Id, 0,
            [new SaveFlowNode(Guid.NewGuid(), NodeKind.Input, string.Empty, 0, 0, [], EvaluatorKind.Anthropic)],
            []);

        await Assert.ThrowsAsync<InvalidFlowException>(() => _handler.HandleAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task HandleAsync_UnknownChat_ThrowsChatNotFoundException()
    {
        var command = new SaveFlowCommand(Guid.NewGuid(), 0, [], []);

        await Assert.ThrowsAsync<ChatNotFoundException>(() => _handler.HandleAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task HandleAsync_ChatOfAnotherUser_ThrowsChatNotFoundException()
    {
        var chat = Chat.Create("Private", Guid.NewGuid(), DateTime.UtcNow);
        await _chatRepository.AddAsync(chat, CancellationToken.None);

        await Assert.ThrowsAsync<ChatNotFoundException>(
            () => _handler.HandleAsync(new SaveFlowCommand(chat.Id, 0, [], []), CancellationToken.None));
    }

    [Fact]
    public async Task HandleAsync_ValidFlow_RecordsAnAuditEvent()
    {
        var chat = await AddChatAsync();
        var inputId = Guid.NewGuid();
        var outputId = Guid.NewGuid();
        var command = new SaveFlowCommand(chat.Id, 0,
            [
                new SaveFlowNode(inputId, NodeKind.Input, string.Empty, 0, 0, [], EvaluatorKind.Anthropic),
                new SaveFlowNode(outputId, NodeKind.Output, string.Empty, 0, 0, [], EvaluatorKind.Anthropic),
            ],
            [new SaveFlowEdge(inputId, outputId, null)]);

        await _handler.HandleAsync(command, CancellationToken.None);

        Assert.Equal(AuditAction.FlowSaved, Assert.Single(_auditLog.Events).Action);
    }

    [Fact]
    public async Task HandleAsync_SavedTwiceInARow_AdvancesTheRevisionEachTime()
    {
        var chat = await AddChatAsync();

        var first = await _handler.HandleAsync(DefaultFlowCommand(chat.Id, 0), CancellationToken.None);
        var second = await _handler.HandleAsync(DefaultFlowCommand(chat.Id, first), CancellationToken.None);

        Assert.Equal(1, first);
        Assert.Equal(2, second);
    }

    [Fact]
    public async Task HandleAsync_StaleRevision_ThrowsFlowChangedExceptionAndKeepsTheStoredFlow()
    {
        var chat = await AddChatAsync();
        await _handler.HandleAsync(DefaultFlowCommand(chat.Id, 0), CancellationToken.None);

        await Assert.ThrowsAsync<FlowChangedException>(
            () => _handler.HandleAsync(DefaultFlowCommand(chat.Id, 0), CancellationToken.None));

        Assert.Equal(1, (await _flowRepository.GetByChatIdAsync(chat.Id, CancellationToken.None)).Revision);
    }

    private static SaveFlowCommand DefaultFlowCommand(Guid chatId, int revision)
    {
        var inputId = Guid.NewGuid();
        var outputId = Guid.NewGuid();

        return new SaveFlowCommand(
            chatId,
            revision,
            [
                new SaveFlowNode(inputId, NodeKind.Input, string.Empty, 0, 0, [], EvaluatorKind.Anthropic),
                new SaveFlowNode(outputId, NodeKind.Output, string.Empty, 0, 0, [], EvaluatorKind.Anthropic),
            ],
            [new SaveFlowEdge(inputId, outputId, null)]);
    }

    private async Task<Chat> AddChatAsync()
    {
        var chat = Chat.Create("Planning", _currentUser.Id, DateTime.UtcNow);
        await _chatRepository.AddAsync(chat, CancellationToken.None);
        return chat;
    }
}
