using System.Net.Http.Json;
using System.Text.RegularExpressions;
using Chatter.Api.Security;
using Chatter.Application.Email;
using Chatter.Tests.Database;
using Chatter.Tests.Email;
using Chatter.Tests.Logging;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Chatter.Tests.Accounts;

public sealed class ChatterApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@example.com";
    public const string PublicUrl = "http://chat.test";

    private static readonly Regex TokenInLink = new(@"/invite/(?<token>\S+)", RegexOptions.Compiled);
    private static readonly Regex ResetLink = new(@"reset-password\?email=\S+&token=(?<token>\S+)", RegexOptions.Compiled);

    private readonly bool _requireTwoFactor;
    private readonly bool _trustForwardedHeaders;
    private readonly string? _webRoot;
    private readonly string _publicUrl;
    private readonly TestDatabase _database = new();
    private readonly string _keysDirectory = Path.Combine(Path.GetTempPath(), "chatter-keys-" + Guid.NewGuid());

    public ChatterApiFactory(bool requireTwoFactor = false, bool trustForwardedHeaders = false, string? webRoot = null, string publicUrl = PublicUrl)
    {
        _publicUrl = publicUrl;
        _requireTwoFactor = requireTwoFactor;
        _trustForwardedHeaders = trustForwardedHeaders;
        _webRoot = webRoot;
    }

    public CapturingEmailSender Emails { get; } = new();

    public CapturingLoggerProvider Logs { get; } = new();

    public HttpClient CreateApiClient()
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add(RequestHeaderRequirement.HeaderName, RequestHeaderRequirement.HeaderValue);
        return client;
    }

    public async Task<HttpClient> CreateSignedInAdminAsync(string password)
    {
        var client = CreateApiClient();
        var invitation = Emails.Sent.Single(message => message.To == AdminEmail);
        var response = await client.PostAsJsonAsync(
            "/api/invitations/accept",
            new { token = TokenFrom(invitation, TokenInLink), password });
        response.EnsureSuccessStatusCode();
        return client;
    }

    public static string InvitationTokenFrom(EmailMessage message)
    {
        return TokenFrom(message, TokenInLink);
    }

    public static string ResetTokenFrom(EmailMessage message)
    {
        return TokenFrom(message, ResetLink);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Chatter", _database.ConnectionString);
        builder.UseSetting("DataProtection:KeysPath", _keysDirectory);
        builder.UseSetting("Providers:UseMocks", "true");
        builder.UseSetting("App:PublicUrl", _publicUrl);
        builder.UseSetting("App:AdminEmail", AdminEmail);
        builder.UseSetting("Security:RequireTwoFactor", _requireTwoFactor ? "true" : "false");
        builder.UseSetting("Security:TrustForwardedHeaders", _trustForwardedHeaders ? "true" : "false");

        if (_webRoot is not null)
        {
            builder.UseSetting("Spa:WebRoot", _webRoot);
        }

        builder.ConfigureLogging(logging => logging.AddProvider(Logs));
        builder.ConfigureTestServices(services => services.AddSingleton<IEmailSender>(Emails));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _database.Dispose();

            if (Directory.Exists(_keysDirectory))
            {
                Directory.Delete(_keysDirectory, recursive: true);
            }
        }
    }

    private static string TokenFrom(EmailMessage message, Regex pattern)
    {
        return Uri.UnescapeDataString(pattern.Match(message.Body).Groups["token"].Value);
    }
}
