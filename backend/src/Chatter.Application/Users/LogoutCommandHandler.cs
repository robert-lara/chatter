using Chatter.Application.Abstractions;

namespace Chatter.Application.Users;

public sealed class LogoutCommandHandler : ICommandHandler<LogoutCommand, Unit>
{
    private readonly ISessionManager _sessionManager;

    public LogoutCommandHandler(ISessionManager sessionManager)
    {
        _sessionManager = sessionManager;
    }

    public async Task<Unit> HandleAsync(LogoutCommand command, CancellationToken cancellationToken)
    {
        await _sessionManager.SignOutAsync(cancellationToken);
        return default;
    }
}
