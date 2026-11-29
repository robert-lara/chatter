using Chatter.Domain.Chats;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chatter.Infrastructure.Persistence;

public sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    private const int MaximumRoleLength = 16;

    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages");
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Id).ValueGeneratedNever();
        builder.Property(message => message.Role).HasConversion<string>().HasMaxLength(MaximumRoleLength);
        builder.Property(message => message.Content).IsRequired();
        builder.Property(message => message.CreatedAtUtc).IsRequired().HasConversion(UtcDateTimeConverter.Create());
        builder.HasIndex(message => new { message.ChatId, message.CreatedAtUtc });
    }
}
