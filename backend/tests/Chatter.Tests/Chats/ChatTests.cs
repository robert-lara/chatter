using Chatter.Domain.Chats;

namespace Chatter.Tests.Chats;

public sealed class ChatTests
{
    private static readonly DateTime Now = new(2026, 11, 16, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_ValidTitle_TrimsTitleAndSetsCreationTime()
    {
        var chat = Chat.Create("  Planning  ", Guid.NewGuid(), Now);

        Assert.Equal("Planning", chat.Title);
        Assert.Equal(Now, chat.CreatedAtUtc);
        Assert.NotEqual(Guid.Empty, chat.Id);
        Assert.Empty(chat.Messages);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_BlankTitle_ThrowsEmptyChatTitleException(string blankTitle)
    {
        Assert.Throws<EmptyChatTitleException>(() => Chat.Create(blankTitle, Guid.NewGuid(), Now));
    }

    [Fact]
    public void Create_TitleLongerThanMaximum_ThrowsChatTitleTooLongException()
    {
        var tooLongTitle = new string('a', Chat.MaximumTitleLength + 1);

        Assert.Throws<ChatTitleTooLongException>(() => Chat.Create(tooLongTitle, Guid.NewGuid(), Now));
    }

    [Fact]
    public void AddMessage_ValidContent_AppendsMessageToChat()
    {
        var chat = Chat.Create("Planning", Guid.NewGuid(), Now);

        var message = chat.AddMessage(MessageRole.User, "Hello", Now);

        Assert.Single(chat.Messages);
        Assert.Equal(chat.Id, message.ChatId);
        Assert.Equal(MessageRole.User, message.Role);
        Assert.Equal("Hello", message.Content);
    }

    [Fact]
    public void AddMessage_BlankContent_ThrowsEmptyMessageContentException()
    {
        var chat = Chat.Create("Planning", Guid.NewGuid(), Now);

        Assert.Throws<EmptyMessageContentException>(() => chat.AddMessage(MessageRole.User, "  ", Now));
    }

    [Fact]
    public void Create_NewChat_RemembersEarlierMessagesUntilTurnedOff()
    {
        var chat = Chat.Create("Planning", Guid.NewGuid(), DateTime.UtcNow);

        Assert.True(chat.UseHistory);

        chat.ChangeHistoryUse(false);

        Assert.False(chat.UseHistory);
    }
}
