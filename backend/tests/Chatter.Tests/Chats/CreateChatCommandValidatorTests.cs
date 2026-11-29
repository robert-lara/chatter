using Chatter.Application.Chats;
using Chatter.Domain.Chats;

namespace Chatter.Tests.Chats;

public sealed class CreateChatCommandValidatorTests
{
    private readonly CreateChatCommandValidator _validator = new();

    [Fact]
    public void Validate_TitlePresent_ReturnsNoErrors()
    {
        var errors = _validator.Validate(new CreateChatCommand("Planning"));

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_TitleBlank_ReturnsTitleError()
    {
        var errors = _validator.Validate(new CreateChatCommand("  "));

        var error = Assert.Single(errors);
        Assert.Equal(nameof(CreateChatCommand.Title), error.Field);
    }

    [Fact]
    public void Validate_TitleTooLong_ReturnsTitleError()
    {
        var errors = _validator.Validate(new CreateChatCommand(new string('a', Chat.MaximumTitleLength + 1)));

        var error = Assert.Single(errors);
        Assert.Equal(nameof(CreateChatCommand.Title), error.Field);
    }
}
