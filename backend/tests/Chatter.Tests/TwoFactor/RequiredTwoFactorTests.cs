using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Chatter.Tests.Accounts;

namespace Chatter.Tests.TwoFactor;

public sealed class RequiredTwoFactorTests : IDisposable
{
    private const string Password = "correct horse battery";

    private readonly ChatterApiFactory _factory = new(requireTwoFactor: true);

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task SignedIn_WithoutTwoFactor_CanOnlyReachSetup()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);

        var chats = await admin.GetAsync("/api/chats");
        var users = await admin.GetAsync("/api/users");
        var me = await admin.GetFromJsonAsync<JsonElement>("/api/auth/me");
        var setup = await admin.PostAsync("/api/auth/two-factor/setup", content: null);

        Assert.Equal(HttpStatusCode.Forbidden, chats.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, users.StatusCode);
        Assert.True(me.GetProperty("requiresTwoFactorSetup").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, setup.StatusCode);
    }

    [Fact]
    public async Task Enable_WhenRequired_OpensTheRestOfTheApp()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);
        var setup = await (await admin.PostAsync("/api/auth/two-factor/setup", content: null)).Content.ReadFromJsonAsync<JsonElement>();
        var key = setup.GetProperty("sharedKey").GetString()!;

        await admin.PostAsJsonAsync("/api/auth/two-factor/enable", new { code = TotpGenerator.CodeFor(key, DateTimeOffset.UtcNow) });

        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/chats")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/users")).StatusCode);
        Assert.False((await admin.GetFromJsonAsync<JsonElement>("/api/auth/me")).GetProperty("requiresTwoFactorSetup").GetBoolean());
    }

    [Fact]
    public async Task Disable_WhenRequired_IsRefused()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);

        var response = await admin.PostAsJsonAsync("/api/auth/two-factor/disable", new { password = Password });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
