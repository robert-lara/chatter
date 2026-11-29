using Chatter.Domain.Flows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chatter.Infrastructure.Persistence;

public sealed class FlowEdgeConfiguration : IEntityTypeConfiguration<FlowEdge>
{
    public void Configure(EntityTypeBuilder<FlowEdge> builder)
    {
        builder.ToTable("FlowEdges");
        builder.HasKey(edge => edge.Id);
        builder.Property(edge => edge.Id).ValueGeneratedNever();
        builder.Property(edge => edge.SourceNodeId).IsRequired();
        builder.Property(edge => edge.TargetNodeId).IsRequired();
        builder.Property(edge => edge.Answer);
    }
}
