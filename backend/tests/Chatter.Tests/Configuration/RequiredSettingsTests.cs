using Chatter.Api.Configuration;
using Microsoft.Extensions.Configuration;

namespace Chatter.Tests.Configuration;

public sealed class RequiredSettingsTests
{
    private static readonly Dictionary<string, string?> LiveSettings = new()
    {
        ["ConnectionStrings:Chatter"] = "Server=db",
        ["App:PublicUrl"] = "https://chat.example.com",
        ["App:AdminEmail"] = "admin@example.com",
        ["Anthropic:ApiKey"] = "sk-test",
        ["SendGrid:ApiKey"] = "SG.test",
        ["SendGrid:FromEmail"] = "chat@example.com",
    };

    [Fact]
    public void EnsureRequiredSettings_EverythingSet_DoesNotThrow()
    {
        Build(LiveSettings).EnsureRequiredSettings();
    }

    [Fact]
    public void EnsureRequiredSettings_NothingSet_NamesEveryMissingSetting()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => Build([]).EnsureRequiredSettings());

        foreach (var name in new[] { "ConnectionStrings__Chatter", "App__PublicUrl", "App__AdminEmail", "Anthropic__ApiKey", "SendGrid__ApiKey", "SendGrid__FromEmail" })
        {
            Assert.Contains(name, exception.Message);
        }
    }

    [Fact]
    public void EnsureRequiredSettings_MocksOn_OnlyNeedsDatabaseAndAppSettings()
    {
        var settings = new Dictionary<string, string?>(LiveSettings) { ["Providers:UseMocks"] = "true" };
        settings.Remove("Anthropic:ApiKey");
        settings.Remove("SendGrid:ApiKey");
        settings.Remove("SendGrid:FromEmail");

        Build(settings).EnsureRequiredSettings();
    }

    [Fact]
    public void EnsureRequiredSettings_PublicUrlNotAWebAddress_Throws()
    {
        var settings = new Dictionary<string, string?>(LiveSettings) { ["App:PublicUrl"] = "chat.example.com" };

        var exception = Assert.Throws<InvalidOperationException>(() => Build(settings).EnsureRequiredSettings());

        Assert.Contains("App__PublicUrl", exception.Message);
    }

    [Fact]
    public void EnsureRequiredSettings_AdminEmailNotAnEmail_Throws()
    {
        var settings = new Dictionary<string, string?>(LiveSettings) { ["App:AdminEmail"] = "not an email" };

        var exception = Assert.Throws<InvalidOperationException>(() => Build(settings).EnsureRequiredSettings());

        Assert.Contains("App__AdminEmail", exception.Message);
    }

    private static IConfiguration Build(Dictionary<string, string?> settings)
    {
        return new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
    }
}
