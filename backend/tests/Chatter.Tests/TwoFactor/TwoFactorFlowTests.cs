using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Chatter.Tests.Accounts;

namespace Chatter.Tests.TwoFactor;

public sealed class TwoFactorFlowTests : IDisposable
{
    private const string Password = "correct horse battery";

    private readonly ChatterApiFactory _factory = new();

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task Enable_WrongCode_ReturnsValidationErrorAndStaysOff()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);
        await BeginSetupAsync(admin);

        var response = await admin.PostAsJsonAsync("/api/auth/two-factor/enable", new { code = "000000" });
        var status = await admin.GetFromJsonAsync<JsonElement>("/api/auth/two-factor");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.False(status.GetProperty("isEnabled").GetBoolean());
    }

    [Fact]
    public async Task Enable_RightCode_TurnsItOnAndGivesTenRecoveryCodes()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);

        var codes = await EnableAsync(admin);

        var status = await admin.GetFromJsonAsync<JsonElement>("/api/auth/two-factor");
        Assert.Equal(10, codes.Count);
        Assert.True(status.GetProperty("isEnabled").GetBoolean());
        Assert.Equal(10, status.GetProperty("recoveryCodesLeft").GetInt32());
        Assert.Equal(HttpStatusCode.OK, (await admin.GetAsync("/api/chats")).StatusCode);
    }

    [Fact]
    public async Task Login_TwoFactorOn_NeedsTheCodeBeforeASessionStarts()
    {
        var key = await EnableAndReturnKeyAsync();
        var client = _factory.CreateApiClient();

        var password = await client.PostAsJsonAsync("/api/auth/login", new { email = ChatterApiFactory.AdminEmail, password = Password });
        var beforeCode = await client.GetAsync("/api/auth/me");
        var wrong = await client.PostAsJsonAsync("/api/auth/login/two-factor", new { code = "000000" });
        var right = await client.PostAsJsonAsync("/api/auth/login/two-factor", new { code = TotpGenerator.CodeFor(key, DateTimeOffset.UtcNow) });
        var afterCode = await client.GetAsync("/api/auth/me");

        var body = await password.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("requiresTwoFactor").GetBoolean());
        Assert.Equal(JsonValueKind.Null, body.GetProperty("user").ValueKind);
        Assert.Equal(HttpStatusCode.Unauthorized, beforeCode.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, right.StatusCode);
        Assert.Equal(HttpStatusCode.OK, afterCode.StatusCode);
    }

    [Fact]
    public async Task Login_TwoFactorCodeWithoutPasswordStep_IsRejected()
    {
        var key = await EnableAndReturnKeyAsync();

        var response = await _factory.CreateApiClient().PostAsJsonAsync(
            "/api/auth/login/two-factor",
            new { code = TotpGenerator.CodeFor(key, DateTimeOffset.UtcNow) });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_RecoveryCode_WorksOnceOnly()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);
        var codes = await EnableAsync(admin);

        var first = await SignInWithRecoveryCodeAsync(codes[0]);
        var second = await SignInWithRecoveryCodeAsync(codes[0]);

        Assert.Equal(HttpStatusCode.OK, first);
        Assert.Equal(HttpStatusCode.Unauthorized, second);
    }

    [Fact]
    public async Task Disable_WrongPassword_IsRefusedAndRightPasswordTurnsItOff()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);
        await EnableAsync(admin);

        var wrong = await admin.PostAsJsonAsync("/api/auth/two-factor/disable", new { password = "not my password" });
        var right = await admin.PostAsJsonAsync("/api/auth/two-factor/disable", new { password = Password });
        var login = await _factory.CreateApiClient().PostAsJsonAsync("/api/auth/login", new { email = ChatterApiFactory.AdminEmail, password = Password });

        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, right.StatusCode);
        Assert.False((await login.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("requiresTwoFactor").GetBoolean());
    }

    private async Task<string> EnableAndReturnKeyAsync()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);
        var key = await BeginSetupAsync(admin);
        await admin.PostAsJsonAsync("/api/auth/two-factor/enable", new { code = TotpGenerator.CodeFor(key, DateTimeOffset.UtcNow) });
        return key;
    }

    private static async Task<IReadOnlyList<string>> EnableAsync(HttpClient client)
    {
        var key = await BeginSetupAsync(client);
        var response = await client.PostAsJsonAsync("/api/auth/two-factor/enable", new { code = TotpGenerator.CodeFor(key, DateTimeOffset.UtcNow) });
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("codes").EnumerateArray().Select(code => code.GetString()!).ToList();
    }

    private static async Task<string> BeginSetupAsync(HttpClient client)
    {
        var response = await client.PostAsync("/api/auth/two-factor/setup", content: null);
        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("sharedKey").GetString()!;
    }

    private async Task<HttpStatusCode> SignInWithRecoveryCodeAsync(string code)
    {
        var client = _factory.CreateApiClient();
        await client.PostAsJsonAsync("/api/auth/login", new { email = ChatterApiFactory.AdminEmail, password = Password });
        return (await client.PostAsJsonAsync("/api/auth/login/recovery-code", new { code })).StatusCode;
    }
}
