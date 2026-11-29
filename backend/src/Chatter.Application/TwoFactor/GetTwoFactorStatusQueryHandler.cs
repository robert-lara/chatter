using Chatter.Application.Abstractions;
using Chatter.Application.Security;

namespace Chatter.Application.TwoFactor;

public sealed class GetTwoFactorStatusQueryHandler : IQueryHandler<GetTwoFactorStatusQuery, TwoFactorStatusDto>
{
    private readonly ITwoFactorAccounts _twoFactorAccounts;
    private readonly ICurrentUser _currentUser;
    private readonly SecurityPolicy _securityPolicy;

    public GetTwoFactorStatusQueryHandler(
        ITwoFactorAccounts twoFactorAccounts,
        ICurrentUser currentUser,
        SecurityPolicy securityPolicy)
    {
        _twoFactorAccounts = twoFactorAccounts;
        _currentUser = currentUser;
        _securityPolicy = securityPolicy;
    }

    public async Task<TwoFactorStatusDto> HandleAsync(GetTwoFactorStatusQuery query, CancellationToken cancellationToken)
    {
        var isEnabled = await _twoFactorAccounts.IsEnabledAsync(_currentUser.Id, cancellationToken);
        var codesLeft = await _twoFactorAccounts.CountRecoveryCodesAsync(_currentUser.Id, cancellationToken);
        return new TwoFactorStatusDto(isEnabled, _securityPolicy.RequireTwoFactor, codesLeft);
    }
}
