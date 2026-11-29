namespace Chatter.Infrastructure.Providers;

public sealed class ProviderOptions
{
    public const string SectionName = "Providers";

    public bool UseMocks { get; init; }

    public string AnthropicBaseUrl { get; init; } = "https://api.anthropic.com";

    public string AnthropicVersion { get; init; } = "2023-06-01";

    public int AnthropicMaxTokens { get; init; } = 1024;

    public string JevBaseUrl { get; init; } = "https://api.typesafe.ai";

    public string JevModel { get; init; } = "jev-latest";

    public int TimeoutSeconds { get; init; } = 60;
}
