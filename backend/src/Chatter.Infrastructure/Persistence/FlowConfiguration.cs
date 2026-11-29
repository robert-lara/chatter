using Chatter.Domain.Chats;
using Chatter.Domain.Flows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chatter.Infrastructure.Persistence;

public sealed class FlowConfiguration : IEntityTypeConfiguration<Flow>
{
    private const string FlowIdColumn = "FlowId";

    public void Configure(EntityTypeBuilder<Flow> builder)
    {
        builder.ToTable("Flows");
        builder.HasKey(flow => flow.Id);
        builder.Property(flow => flow.Id).ValueGeneratedNever();
        builder.Property(flow => flow.Revision).IsRequired();
        builder.HasIndex(flow => flow.ChatId).IsUnique();
        builder.HasOne<Chat>().WithMany().HasForeignKey(flow => flow.ChatId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(flow => flow.Nodes)
            .WithOne()
            .HasForeignKey(FlowIdColumn)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(flow => flow.Edges)
            .WithOne()
            .HasForeignKey(FlowIdColumn)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(flow => flow.Nodes).UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation(flow => flow.Edges).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
