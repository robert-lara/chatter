using Chatter.Application.Validation;
using Chatter.Domain.Chats;

namespace Chatter.Application.Chats;

public static class ChatTitlePolicy
{
    public static IReadOnlyList<ValidationError> Check(string field, string title)
    {
        var errors = new List<ValidationError>();
        var trimmed = title.Trim();

        if (trimmed.Length == 0)
        {
            errors.Add(new ValidationError(field, "The title must not be empty."));
        }

        if (trimmed.Length > Chat.MaximumTitleLength)
        {
            errors.Add(new ValidationError(field, $"The title must not be longer than {Chat.MaximumTitleLength} characters."));
        }

        return errors;
    }
}
