namespace Chatter.Domain.Users;

public sealed class Invitation
{
    private static readonly TimeSpan ValidityPeriod = TimeSpan.FromDays(7);

    private Invitation()
    {
        Email = string.Empty;
        TokenHash = string.Empty;
    }

    private Invitation(string email, string tokenHash, UserRole role, Guid createdByUserId, DateTime createdAtUtc)
    {
        Id = Guid.NewGuid();
        Email = email;
        TokenHash = tokenHash;
        Role = role;
        CreatedByUserId = createdByUserId;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = createdAtUtc.Add(ValidityPeriod);
    }

    public Guid Id { get; private set; }

    public string Email { get; private set; }

    public string TokenHash { get; private set; }

    public UserRole Role { get; private set; }

    public Guid CreatedByUserId { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime ExpiresAtUtc { get; private set; }

    public DateTime? AcceptedAtUtc { get; private set; }

    public static Invitation Create(
        string email,
        string tokenHash,
        UserRole role,
        Guid createdByUserId,
        DateTime createdAtUtc)
    {
        return new Invitation(email.Trim().ToLowerInvariant(), tokenHash, role, createdByUserId, createdAtUtc);
    }

    public bool IsUsable(DateTime nowUtc)
    {
        return AcceptedAtUtc is null && nowUtc < ExpiresAtUtc;
    }

    public void Accept(DateTime nowUtc)
    {
        if (!IsUsable(nowUtc))
        {
            throw new InvitationNotUsableException();
        }

        AcceptedAtUtc = nowUtc;
    }
}
