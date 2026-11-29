using Chatter.Application.Chats;
using Chatter.Application.Security;
using Chatter.Tests.Security;

namespace Chatter.Tests.Chats;

public sealed class CreateChatCommandHandlerTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 16, 12, 0, 0, TimeSpan.Zero);

    private readonly InMemoryChatRepository _repository = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly RecordingAuditLog _auditLog = new();
    private readonly CreateChatCommandHandler _handler;

    public CreateChatCommandHandlerTests()
    {
        _handler = new CreateChatCommandHandler(_repository, _currentUser, _auditLog, new FixedTimeProvider(Now));
    }

    [Fact]
    public async Task HandleAsync_ValidTitle_AddsChatAndReturnsItsId()
    {
        var chatId = await _handler.HandleAsync(new CreateChatCommand("Planning"), CancellationToken.None);

        var added = Assert.Single(_repository.Added);
        Assert.Equal(chatId, added.Id);
        Assert.Equal("Planning", added.Title);
        Assert.Equal(Now.UtcDateTime, added.CreatedAtUtc);
        Assert.Equal(_currentUser.Id, added.CreatedByUserId);
    }

    [Fact]
    public async Task HandleAsync_ValidTitle_RecordsAnAuditEvent()
    {
        await _handler.HandleAsync(new CreateChatCommand("Planning"), CancellationToken.None);

        var recorded = Assert.Single(_auditLog.Events);
        Assert.Equal(AuditAction.ChatCreated, recorded.Action);
        Assert.Equal(_currentUser.Email, recorded.Actor);
    }
}
