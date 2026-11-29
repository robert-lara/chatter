namespace Chatter.Application.Validation;

public interface IValidator<in TRequest>
{
    IReadOnlyList<ValidationError> Validate(TRequest request);
}
