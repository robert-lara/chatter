using Chatter.Application.Abstractions;

namespace Chatter.Application.Users;

public sealed class ListUsersQueryHandler : IQueryHandler<ListUsersQuery, IReadOnlyList<UserDto>>
{
    private readonly IUserReader _userReader;

    public ListUsersQueryHandler(IUserReader userReader)
    {
        _userReader = userReader;
    }

    public Task<IReadOnlyList<UserDto>> HandleAsync(ListUsersQuery query, CancellationToken cancellationToken)
    {
        return _userReader.ListAsync(cancellationToken);
    }
}
