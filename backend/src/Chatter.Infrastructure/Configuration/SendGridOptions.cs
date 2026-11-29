namespace Chatter.Infrastructure.Configuration;

public sealed class SendGridOptions
{
    public const string SectionName = "SendGrid";

    public string ApiKey { get; init; } = string.Empty;

    public string FromEmail { get; init; } = string.Empty;

    public string BaseUrl { get; init; } = "https://api.sendgrid.com";
}
