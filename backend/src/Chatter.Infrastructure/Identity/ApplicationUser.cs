using Microsoft.AspNetCore.Identity;

namespace Chatter.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAtUtc { get; set; }
}
