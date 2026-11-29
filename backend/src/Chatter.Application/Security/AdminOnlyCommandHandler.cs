using Chatter.Application.Abstractions;

namespace Chatter.Application.Security;

public sealed class AdminOnlyCommandHandler<TCommand, TResult> : ICommandHandler<TCommand, TResult>
{
    private readonly ICurrentUser _currentUser;
    private readonly ICommandHandler<TCommand, TResult> _inner;

    public AdminOnlyCommandHandler(ICurrentUser currentUser, ICommandHandler<TCommand, TResult> inner)
    {
        _currentUser = currentUser;
        _inner = inner;
    }

    public Task<TResult> HandleAsync(TCommand command, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAdmin)
        {
            throw new ForbiddenException();
        }

        return _inner.HandleAsync(command, cancellationToken);
    }
}
