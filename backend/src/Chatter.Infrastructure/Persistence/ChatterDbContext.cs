using Chatter.Domain.Chats;
using Chatter.Domain.Flows;
using Chatter.Domain.Security;
using Chatter.Domain.Users;
using Chatter.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Chatter.Infrastructure.Persistence;

public sealed class ChatterDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ChatterDbContext(DbContextOptions<ChatterDbContext> options)
        : base(options)
    {
    }

    public DbSet<Chat> Chats => Set<Chat>();

    public DbSet<Flow> Flows => Set<Flow>();

    public DbSet<Invitation> Invitations => Set<Invitation>();

    public DbSet<AuditEntry> AuditEntries => Set<AuditEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ChatterDbContext).Assembly);
    }
}
