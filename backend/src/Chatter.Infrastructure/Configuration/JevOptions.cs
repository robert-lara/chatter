namespace Chatter.Infrastructure.Configuration;

public sealed class JevOptions
{
    public const string SectionName = "Jev";

    public string ApiKey { get; init; } = string.Empty;
}
