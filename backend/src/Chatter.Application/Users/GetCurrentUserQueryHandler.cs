using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.Users;

public sealed class GetCurrentUserQueryHandler : IQueryHandler<GetCurrentUserQuery, CurrentUserDto>
{
    private readonly ICurrentUser _currentUser;
    private readonly IUserReader _userReader;
    private readonly SecurityPolicy _securityPolicy;

    public GetCurrentUserQueryHandler(ICurrentUser currentUser, IUserReader userReader, SecurityPolicy securityPolicy)
    {
        _currentUser = currentUser;
        _userReader = userReader;
        _securityPolicy = securityPolicy;
    }

    public async Task<CurrentUserDto> HandleAsync(GetCurrentUserQuery query, CancellationToken cancellationToken)
    {
        var user = await _userReader.ReadAsync(_currentUser.Id, cancellationToken);
        var requiresSetup = _securityPolicy.RequireTwoFactor && !_currentUser.IsTwoFactorVerified;
        return new CurrentUserDto(user, requiresSetup);
    }
}
