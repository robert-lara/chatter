using Chatter.Application.Chats;

namespace Chatter.Tests.Chats;

public sealed class SendMessageCommandValidatorTests
{
    private readonly SendMessageCommandValidator _validator = new();

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_BlankContent_ReturnsError(string content)
    {
        var errors = _validator.Validate(new SendMessageCommand(Guid.NewGuid(), content));

        Assert.Single(errors);
    }

    [Fact]
    public void Validate_TextContent_ReturnsNoErrors()
    {
        var errors = _validator.Validate(new SendMessageCommand(Guid.NewGuid(), "hello"));

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_ContentLongerThanTheLimit_ReturnsError()
    {
        var content = new string('a', Chatter.Domain.Chats.Chat.MaximumUserMessageLength + 1);

        var errors = _validator.Validate(new SendMessageCommand(Guid.NewGuid(), content));

        Assert.Single(errors);
    }
}
