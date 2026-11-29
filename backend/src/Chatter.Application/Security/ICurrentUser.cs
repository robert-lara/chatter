using Chatter.Domain.Users;

namespace Chatter.Application.Security;

public interface ICurrentUser
{
    bool IsSignedIn { get; }

    bool IsAdmin { get; }

    bool IsTwoFactorVerified { get; }

    Guid Id { get; }

    string Email { get; }

    UserRole Role { get; }
}
