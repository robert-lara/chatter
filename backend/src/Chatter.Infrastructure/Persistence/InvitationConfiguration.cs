using Chatter.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chatter.Infrastructure.Persistence;

public sealed class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
{
    private const int MaximumEmailLength = 256;
    private const int MaximumTokenHashLength = 64;
    private const int MaximumRoleLength = 32;

    public void Configure(EntityTypeBuilder<Invitation> builder)
    {
        builder.ToTable("Invitations");
        builder.HasKey(invitation => invitation.Id);
        builder.Property(invitation => invitation.Id).ValueGeneratedNever();
        builder.Property(invitation => invitation.Email).IsRequired().HasMaxLength(MaximumEmailLength);
        builder.Property(invitation => invitation.TokenHash).IsRequired().HasMaxLength(MaximumTokenHashLength);
        builder.HasIndex(invitation => invitation.TokenHash).IsUnique();
        builder.Property(invitation => invitation.Role).HasConversion<string>().HasMaxLength(MaximumRoleLength);
        builder.Property(invitation => invitation.CreatedAtUtc).HasConversion(UtcDateTimeConverter.Create());
        builder.Property(invitation => invitation.ExpiresAtUtc).HasConversion(UtcDateTimeConverter.Create());
    }
}
