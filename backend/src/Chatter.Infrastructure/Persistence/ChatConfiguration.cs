using Chatter.Domain.Chats;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chatter.Infrastructure.Persistence;

public sealed class ChatConfiguration : IEntityTypeConfiguration<Chat>
{
    public void Configure(EntityTypeBuilder<Chat> builder)
    {
        builder.ToTable("Chats");
        builder.HasKey(chat => chat.Id);
        builder.Property(chat => chat.Id).ValueGeneratedNever();
        builder.Property(chat => chat.Title).IsRequired().HasMaxLength(Chat.MaximumTitleLength);
        builder.Property(chat => chat.UseHistory).HasDefaultValue(true);
        builder.Property(chat => chat.CreatedAtUtc).IsRequired().HasConversion(UtcDateTimeConverter.Create());
        builder.HasMany(chat => chat.Messages)
            .WithOne()
            .HasForeignKey(message => message.ChatId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(chat => chat.Messages).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
