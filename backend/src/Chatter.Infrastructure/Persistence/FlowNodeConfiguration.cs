using System.Text.Json;
using Chatter.Domain.Flows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Chatter.Infrastructure.Persistence;

public sealed class FlowNodeConfiguration : IEntityTypeConfiguration<FlowNode>
{
    private const int MaximumKindLength = 32;

    public void Configure(EntityTypeBuilder<FlowNode> builder)
    {
        builder.ToTable("FlowNodes");
        builder.HasKey(node => node.Id);
        builder.Property(node => node.Id).ValueGeneratedNever();
        builder.Property(node => node.Kind).HasConversion<string>().HasMaxLength(MaximumKindLength);
        builder.Property(node => node.PromptText).IsRequired();
        builder.Property(node => node.X).IsRequired();
        builder.Property(node => node.Y).IsRequired();
        builder.Property(node => node.Evaluator).HasConversion<string>().HasMaxLength(MaximumKindLength);
        builder.Property(node => node.Answers)
            .IsRequired()
            .HasConversion(
                answers => JsonSerializer.Serialize(answers, JsonSerializerOptions.Default),
                json => JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default)!,
                new ValueComparer<IReadOnlyList<string>>(
                    (first, second) => first!.SequenceEqual(second!),
                    answers => answers.Aggregate(0, (hash, answer) => HashCode.Combine(hash, answer)),
                    answers => answers.ToList()));
    }
}
