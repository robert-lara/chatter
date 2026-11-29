using Chatter.Application.Chats;
using Chatter.Application.Flows;
using Chatter.Application.Providers;
using Chatter.Domain.Chats;
using Chatter.Domain.Flows;
using Chatter.Infrastructure.Prompts;
using Chatter.Tests.Flows;
using Chatter.Tests.Security;

namespace Chatter.Tests.Chats;

public sealed class SendMessageCommandHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 16, 12, 0, 0, TimeSpan.Zero);

    private readonly InMemoryChatRepository _chatRepository = new();
    private readonly InMemoryFlowRepository _flowRepository = new();
    private readonly RecordingPromptRunner _promptRunner = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly SendMessageCommandHandler _handler;

    public SendMessageCommandHandlerTests()
    {
        _handler = new SendMessageCommandHandler(
            _chatRepository,
            _flowRepository,
            new FlowRunner(_promptRunner, [new MockConditionEvaluator(EvaluatorKind.Anthropic)]),
            _currentUser,
            new FixedTimeProvider(Now));
    }

    [Fact]
    public async Task HandleAsync_DefaultFlow_RepliesWithTheUserMessage()
    {
        var chat = await AddChatAsync();

        var result = await _handler.HandleAsync(new SendMessageCommand(chat.Id, "hello"), CancellationToken.None);

        Assert.Equal("hello", result.UserMessage.Content);
        Assert.Equal(MessageRole.User, result.UserMessage.Role);
        Assert.Equal("hello", result.ReplyMessage.Content);
        Assert.Equal(MessageRole.Assistant, result.ReplyMessage.Role);
    }

    [Fact]
    public async Task HandleAsync_FlowWithRunPrompt_RepliesWithModelOutput()
    {
        var chat = await AddChatAsync();
        var input = FlowNode.CreateInput();
        var prompt = FlowNode.CreateRunPrompt("Answer");
        var output = FlowNode.CreateOutput();
        _flowRepository.Store(Flow.Create(
            chat.Id,
            [input, prompt, output],
            [FlowEdge.Connect(input, prompt), FlowEdge.Connect(prompt, output)]));

        var result = await _handler.HandleAsync(new SendMessageCommand(chat.Id, "hi"), CancellationToken.None);

        Assert.Equal("reply to <hi> under <Answer>", result.ReplyMessage.Content);
    }

    [Fact]
    public async Task HandleAsync_ValidMessage_StoresBothMessagesOnTheChat()
    {
        var chat = await AddChatAsync();

        await _handler.HandleAsync(new SendMessageCommand(chat.Id, "hello"), CancellationToken.None);

        Assert.Equal(new[] { MessageRole.User, MessageRole.Assistant }, chat.Messages.Select(message => message.Role));
        Assert.Equal(1, _chatRepository.SaveCount);
    }

    [Fact]
    public async Task HandleAsync_ProviderFails_StoresNothingSoTheUserCanTryAgain()
    {
        var chat = await AddChatAsync();
        var failingHandler = NewHandler(new FailingPromptRunner());
        _flowRepository.Store(RunPromptFlow(chat.Id));

        await Assert.ThrowsAsync<ProviderCallFailedException>(
            () => failingHandler.HandleAsync(new SendMessageCommand(chat.Id, "hello"), CancellationToken.None));

        Assert.Empty(chat.Messages);
        Assert.Equal(0, _chatRepository.SaveCount);
    }

    [Fact]
    public async Task HandleAsync_SecondMessage_SendsTheFirstExchangeAsHistory()
    {
        var chat = await AddChatAsync();
        _flowRepository.Store(RunPromptFlow(chat.Id));
        await _handler.HandleAsync(new SendMessageCommand(chat.Id, "first"), CancellationToken.None);

        await _handler.HandleAsync(new SendMessageCommand(chat.Id, "second"), CancellationToken.None);

        var history = _promptRunner.Requests[1].History;
        Assert.Equal(new[] { MessageRole.User, MessageRole.Assistant }, history.Select(turn => turn.Role));
        Assert.Equal("first", history[0].Content);
    }

    [Fact]
    public async Task HandleAsync_HistoryTurnedOff_SendsNoHistory()
    {
        var chat = await AddChatAsync();
        _flowRepository.Store(RunPromptFlow(chat.Id));
        await _handler.HandleAsync(new SendMessageCommand(chat.Id, "first"), CancellationToken.None);
        chat.ChangeHistoryUse(false);

        await _handler.HandleAsync(new SendMessageCommand(chat.Id, "second"), CancellationToken.None);

        Assert.Empty(_promptRunner.Requests[1].History);
    }

    [Fact]
    public async Task HandleAsync_LongConversation_SendsOnlyTheLastTenMessages()
    {
        var chat = await AddChatAsync();
        _flowRepository.Store(RunPromptFlow(chat.Id));
        for (var index = 0; index < 12; index++)
        {
            chat.AddMessage(index % 2 == 0 ? MessageRole.User : MessageRole.Assistant, $"m{index}", Now.UtcDateTime.AddSeconds(index));
        }

        await _handler.HandleAsync(new SendMessageCommand(chat.Id, "latest"), CancellationToken.None);

        var history = Assert.Single(_promptRunner.Requests).History;
        Assert.Equal(10, history.Count);
        Assert.Equal("m2", history[0].Content);
    }

    [Fact]
    public async Task HandleAsync_UnknownChat_ThrowsChatNotFoundException()
    {
        var command = new SendMessageCommand(Guid.NewGuid(), "hello");

        await Assert.ThrowsAsync<ChatNotFoundException>(() => _handler.HandleAsync(command, CancellationToken.None));
    }

    [Fact]
    public async Task HandleAsync_ChatOfAnotherUser_ThrowsChatNotFoundException()
    {
        var chat = Chat.Create("Private", Guid.NewGuid(), Now.UtcDateTime);
        await _chatRepository.AddAsync(chat, CancellationToken.None);

        await Assert.ThrowsAsync<ChatNotFoundException>(
            () => _handler.HandleAsync(new SendMessageCommand(chat.Id, "hello"), CancellationToken.None));
    }

    private SendMessageCommandHandler NewHandler(IPromptRunner promptRunner)
    {
        return new SendMessageCommandHandler(
            _chatRepository,
            _flowRepository,
            new FlowRunner(promptRunner, [new MockConditionEvaluator(EvaluatorKind.Anthropic)]),
            _currentUser,
            new FixedTimeProvider(Now));
    }

    private static Flow RunPromptFlow(Guid chatId)
    {
        var input = FlowNode.CreateInput();
        var prompt = FlowNode.CreateRunPrompt("Answer");
        var output = FlowNode.CreateOutput();

        return Flow.Create(chatId, [input, prompt, output], [FlowEdge.Connect(input, prompt), FlowEdge.Connect(prompt, output)]);
    }

    private sealed class FailingPromptRunner : IPromptRunner
    {
        public Task<string> RunAsync(PromptRequest request, CancellationToken cancellationToken)
        {
            throw new ProviderCallFailedException("Anthropic", "500 overloaded");
        }
    }

    private async Task<Chat> AddChatAsync()
    {
        var chat = Chat.Create("Planning", _currentUser.Id, Now.UtcDateTime);
        await _chatRepository.AddAsync(chat, CancellationToken.None);
        return chat;
    }
}
