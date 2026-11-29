using System.ComponentModel.DataAnnotations;
using Chatter.Application.Validation;

namespace Chatter.Application.Invitations;

public sealed class CreateInvitationCommandValidator : IValidator<CreateInvitationCommand>
{
    private static readonly EmailAddressAttribute EmailCheck = new();

    public IReadOnlyList<ValidationError> Validate(CreateInvitationCommand request)
    {
        if (EmailCheck.IsValid(request.Email.Trim()))
        {
            return [];
        }

        return [new ValidationError(nameof(request.Email), "Enter a valid email address.")];
    }
}
