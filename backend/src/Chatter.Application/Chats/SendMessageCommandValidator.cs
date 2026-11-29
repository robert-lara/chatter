using Chatter.Application.Validation;
using Chatter.Domain.Chats;

namespace Chatter.Application.Chats;

public sealed class SendMessageCommandValidator : IValidator<SendMessageCommand>
{
    public IReadOnlyList<ValidationError> Validate(SendMessageCommand request)
    {
        var errors = new List<ValidationError>();

        if (string.IsNullOrWhiteSpace(request.Content))
        {
            errors.Add(new ValidationError(nameof(request.Content), "The message must not be empty."));
        }

        if (request.Content.Length > Chat.MaximumUserMessageLength)
        {
            errors.Add(new ValidationError(
                nameof(request.Content),
                $"The message must not be longer than {Chat.MaximumUserMessageLength} characters."));
        }

        return errors;
    }
}
