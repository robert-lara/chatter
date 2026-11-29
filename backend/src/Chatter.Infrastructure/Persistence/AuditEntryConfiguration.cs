using Chatter.Domain.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chatter.Infrastructure.Persistence;

public sealed class AuditEntryConfiguration : IEntityTypeConfiguration<AuditEntry>
{
    private const int MaximumFieldLength = 256;

    public void Configure(EntityTypeBuilder<AuditEntry> builder)
    {
        builder.ToTable("AuditEntries");
        builder.HasKey(entry => entry.Id);
        builder.Property(entry => entry.Id).ValueGeneratedNever();
        builder.Property(entry => entry.Action).IsRequired().HasMaxLength(MaximumFieldLength);
        builder.Property(entry => entry.Actor).IsRequired().HasMaxLength(MaximumFieldLength);
        builder.Property(entry => entry.Subject).IsRequired().HasMaxLength(MaximumFieldLength);
        builder.Property(entry => entry.OccurredAtUtc).HasConversion(UtcDateTimeConverter.Create());
        builder.HasIndex(entry => entry.OccurredAtUtc);
    }
}
