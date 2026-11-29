using Chatter.Application.Abstractions;

namespace Chatter.Application.Security;

public sealed class AdminOnlyQueryHandler<TQuery, TResult> : IQueryHandler<TQuery, TResult>
{
    private readonly ICurrentUser _currentUser;
    private readonly IQueryHandler<TQuery, TResult> _inner;

    public AdminOnlyQueryHandler(ICurrentUser currentUser, IQueryHandler<TQuery, TResult> inner)
    {
        _currentUser = currentUser;
        _inner = inner;
    }

    public Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsAdmin)
        {
            throw new ForbiddenException();
        }

        return _inner.HandleAsync(query, cancellationToken);
    }
}
