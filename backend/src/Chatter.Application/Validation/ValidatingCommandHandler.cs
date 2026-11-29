using Chatter.Application.Abstractions;

namespace Chatter.Application.Validation;

public sealed class ValidatingCommandHandler<TCommand, TResult> : ICommandHandler<TCommand, TResult>
{
    private readonly IValidator<TCommand> _validator;
    private readonly ICommandHandler<TCommand, TResult> _inner;

    public ValidatingCommandHandler(IValidator<TCommand> validator, ICommandHandler<TCommand, TResult> inner)
    {
        _validator = validator;
        _inner = inner;
    }

    public Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        var errors = _validator.Validate(command);
        if (errors.Count > 0)
        {
            throw new ValidationFailedException(errors);
        }

        return _inner.HandleAsync(command, cancellationToken);
    }
}
