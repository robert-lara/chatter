using System.ComponentModel.DataAnnotations;

namespace Chatter.Api.Configuration;

public static class RequiredSettings
{
    private const string UseMocksKey = "Providers:UseMocks";
    private const string ConnectionStringKey = "ConnectionStrings:Chatter";
    private const string PublicUrlKey = "App:PublicUrl";
    private const string AdminEmailKey = "App:AdminEmail";

    private static readonly string[] LiveOnlyKeys = ["Anthropic:ApiKey", "SendGrid:ApiKey", "SendGrid:FromEmail"];
    private static readonly EmailAddressAttribute EmailCheck = new();

    public static void EnsureRequiredSettings(this IConfiguration configuration)
    {
        var problems = FindMissing(configuration).Select(key => $"{ToEnvironmentName(key)} is missing.").ToList();
        problems.AddRange(FindInvalid(configuration));

        if (problems.Count > 0)
        {
            throw new InvalidOperationException(
                "Chatter cannot start because of its settings:\n  " + string.Join("\n  ", problems) +
                "\nSet them as environment variables. See the Configuration table in the README for the full list.");
        }
    }

    private static IEnumerable<string> FindMissing(IConfiguration configuration)
    {
        var required = new List<string> { ConnectionStringKey, PublicUrlKey, AdminEmailKey };

        if (!configuration.GetValue<bool>(UseMocksKey))
        {
            required.AddRange(LiveOnlyKeys);
        }

        return required.Where(key => string.IsNullOrWhiteSpace(configuration[key]));
    }

    private static IEnumerable<string> FindInvalid(IConfiguration configuration)
    {
        var publicUrl = configuration[PublicUrlKey];
        var adminEmail = configuration[AdminEmailKey];
        var isUrlSet = !string.IsNullOrWhiteSpace(publicUrl);
        var isEmailSet = !string.IsNullOrWhiteSpace(adminEmail);

        if (isUrlSet && !IsWebAddress(publicUrl!))
        {
            yield return $"{ToEnvironmentName(PublicUrlKey)} must be a full web address such as https://chat.example.com.";
        }

        if (isEmailSet && !EmailCheck.IsValid(adminEmail))
        {
            yield return $"{ToEnvironmentName(AdminEmailKey)} must be an email address.";
        }
    }

    private static bool IsWebAddress(string text)
    {
        return Uri.TryCreate(text, UriKind.Absolute, out var uri) && uri.Scheme is "http" or "https";
    }

    private static string ToEnvironmentName(string key)
    {
        return key.Replace(":", "__");
    }
}
