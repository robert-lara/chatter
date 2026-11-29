using Chatter.Application.Validation;

namespace Chatter.Application.Chats;

public sealed class CreateChatCommandValidator : IValidator<CreateChatCommand>
{
    public IReadOnlyList<ValidationError> Validate(CreateChatCommand request)
    {
        return ChatTitlePolicy.Check(nameof(request.Title), request.Title);
    }
}
