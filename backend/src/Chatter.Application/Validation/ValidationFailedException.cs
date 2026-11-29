namespace Chatter.Application.Validation;

public sealed class ValidationFailedException : Exception
{
    public ValidationFailedException(IReadOnlyList<ValidationError> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }

    public IReadOnlyList<ValidationError> Errors { get; }
}
