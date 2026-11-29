using Chatter.Application.Chats;
using Chatter.Application.Security;
using Chatter.Domain.Chats;
using Chatter.Tests.Security;

namespace Chatter.Tests.Chats;

public sealed class RenameAndDeleteChatTests
{
    private readonly InMemoryChatRepository _repository = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly RecordingAuditLog _auditLog = new();
    private readonly RenameChatCommandHandler _rename;
    private readonly DeleteChatCommandHandler _delete;

    public RenameAndDeleteChatTests()
    {
        _rename = new RenameChatCommandHandler(_repository, _currentUser, _auditLog);
        _delete = new DeleteChatCommandHandler(_repository, _currentUser, _auditLog);
    }

    [Fact]
    public async Task Rename_OwnChat_ChangesTheTitleAndRecordsIt()
    {
        var chat = await AddChatAsync(_currentUser.Id);

        await _rename.HandleAsync(new RenameChatCommand(chat.Id, "  New name  "), CancellationToken.None);

        Assert.Equal("New name", chat.Title);
        Assert.Equal(AuditAction.ChatRenamed, Assert.Single(_auditLog.Events).Action);
    }

    [Fact]
    public async Task Rename_ChatOfAnotherUser_ThrowsChatNotFoundException()
    {
        var chat = await AddChatAsync(Guid.NewGuid());

        await Assert.ThrowsAsync<ChatNotFoundException>(
            () => _rename.HandleAsync(new RenameChatCommand(chat.Id, "Mine now"), CancellationToken.None));
        Assert.Equal("Old name", chat.Title);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_BlankTitle_ReturnsError(string title)
    {
        var errors = new RenameChatCommandValidator().Validate(new RenameChatCommand(Guid.NewGuid(), title));

        Assert.Single(errors);
    }

    [Fact]
    public void Validate_TitleTooLong_ReturnsError()
    {
        var title = new string('a', Chat.MaximumTitleLength + 1);

        var errors = new RenameChatCommandValidator().Validate(new RenameChatCommand(Guid.NewGuid(), title));

        Assert.Single(errors);
    }

    [Fact]
    public async Task Delete_OwnChat_RemovesItAndRecordsIt()
    {
        var chat = await AddChatAsync(_currentUser.Id);

        await _delete.HandleAsync(new DeleteChatCommand(chat.Id), CancellationToken.None);

        Assert.Empty(_repository.Added);
        Assert.Equal(AuditAction.ChatDeleted, Assert.Single(_auditLog.Events).Action);
    }

    [Fact]
    public async Task Delete_ChatOfAnotherUser_ThrowsChatNotFoundExceptionAndKeepsTheChat()
    {
        var chat = await AddChatAsync(Guid.NewGuid());

        await Assert.ThrowsAsync<ChatNotFoundException>(
            () => _delete.HandleAsync(new DeleteChatCommand(chat.Id), CancellationToken.None));
        Assert.Single(_repository.Added);
    }

    private async Task<Chat> AddChatAsync(Guid ownerId)
    {
        var chat = Chat.Create("Old name", ownerId, DateTime.UtcNow);
        await _repository.AddAsync(chat, CancellationToken.None);
        return chat;
    }
}
