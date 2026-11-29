namespace Chatter.Infrastructure.Configuration;

public sealed class AppOptions
{
    public const string SectionName = "App";

    public string PublicUrl { get; init; } = string.Empty;

    public string AdminEmail { get; init; } = string.Empty;
}
