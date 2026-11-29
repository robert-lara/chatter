using Chatter.Application.Security;
using Chatter.Domain.Users;

namespace Chatter.Tests.Security;

public sealed class FakeCurrentUser : ICurrentUser
{
    public FakeCurrentUser(Guid? id = null, string email = "user@example.com", UserRole role = UserRole.Member)
    {
        Id = id ?? Guid.NewGuid();
        Email = email;
        Role = role;
    }

    public bool IsSignedIn => true;

    public bool IsAdmin => Role == UserRole.Admin;

    public bool IsTwoFactorVerified => false;

    public Guid Id { get; }

    public string Email { get; }

    public UserRole Role { get; }
}
