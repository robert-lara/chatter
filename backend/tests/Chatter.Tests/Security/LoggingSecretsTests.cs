using System.Net.Http.Json;
using Chatter.Tests.Accounts;

namespace Chatter.Tests.Security;

public sealed class LoggingSecretsTests : IDisposable
{
    private const string Password = "correct horse battery";
    private const string MessageText = "TOPSECRET-MESSAGE-TEXT";
    private const string QuerySecret = "QUERYSECRET123";

    private readonly ChatterApiFactory _factory = new();

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task Logs_SignInChatResetAndInvitationFlows_ContainNoSecrets()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);
        var invitationToken = ChatterApiFactory.InvitationTokenFrom(_factory.Emails.Sent.Single());
        var chat = await (await admin.PostAsJsonAsync("/api/chats", new { title = "Private title" }))
            .Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        var chatId = chat.GetProperty("id").GetGuid();
        await admin.PostAsJsonAsync($"/api/chats/{chatId}/messages", new { content = MessageText });
        await _factory.CreateApiClient().PostAsJsonAsync("/api/auth/login", new { email = ChatterApiFactory.AdminEmail, password = "wrong password here" });
        await admin.PostAsJsonAsync("/api/auth/forgot-password", new { email = ChatterApiFactory.AdminEmail });
        var resetToken = ChatterApiFactory.ResetTokenFrom(_factory.Emails.Sent.Last());
        await admin.GetAsync($"/api/auth/me?token={QuerySecret}");
        await admin.GetAsync($"/invite/{invitationToken}");

        var logs = string.Join("\n", _factory.Logs.Lines);

        Assert.Contains("/api/auth/me", logs);
        Assert.Contains("/invite/[redacted]", logs);
        foreach (var secret in new[] { invitationToken, resetToken, Password, "wrong password here", MessageText, "Private title", QuerySecret, ChatterApiFactory.AdminEmail })
        {
            Assert.DoesNotContain(secret, logs);
        }
    }

    [Fact]
    public async Task Logs_PathWithEncodedLineBreak_StaysOnOneLine()
    {
        await _factory.CreateApiClient().GetAsync("/api/nothing%0AFORGED-LOG-ENTRY");

        var entry = Assert.Single(_factory.Logs.Lines, line => line.Contains("FORGED-LOG-ENTRY"));
        Assert.DoesNotContain("\n", entry);
        Assert.Contains("/api/nothing_FORGED-LOG-ENTRY", entry);
    }
}
