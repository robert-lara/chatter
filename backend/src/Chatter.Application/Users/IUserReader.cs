namespace Chatter.Application.Users;

public interface IUserReader
{
    Task<IReadOnlyList<UserDto>> ListAsync(CancellationToken cancellationToken);

    Task<UserDto> ReadAsync(Guid userId, CancellationToken cancellationToken);
}
