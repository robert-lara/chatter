using Chatter.Application.Validation;

namespace Chatter.Application.Chats;

public sealed class RenameChatCommandValidator : IValidator<RenameChatCommand>
{
    public IReadOnlyList<ValidationError> Validate(RenameChatCommand request)
    {
        return ChatTitlePolicy.Check(nameof(request.Title), request.Title);
    }
}
