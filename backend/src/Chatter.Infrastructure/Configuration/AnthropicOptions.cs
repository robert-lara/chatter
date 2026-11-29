namespace Chatter.Infrastructure.Configuration;

public sealed class AnthropicOptions
{
    public const string SectionName = "Anthropic";
    public const string DefaultModel = "claude-sonnet-5-5";

    public string ApiKey { get; init; } = string.Empty;

    public string Model { get; init; } = DefaultModel;
}
