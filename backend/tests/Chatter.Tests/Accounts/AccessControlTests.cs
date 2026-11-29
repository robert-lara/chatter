using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chatter.Tests.Accounts;

public sealed class AccessControlTests : IDisposable
{
    private const string Password = "correct horse battery";

    private readonly ChatterApiFactory _factory = new();

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task GetChat_ChatOfAnotherUser_ReturnsNotFound()
    {
        var (owner, other) = await TwoUsersAsync();
        var chatId = await CreateChatAsync(owner);

        var response = await other.GetAsync($"/api/chats/{chatId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ListChats_TwoUsers_EachSeesOnlyOwnChats()
    {
        var (owner, other) = await TwoUsersAsync();
        await CreateChatAsync(owner);

        var ownerChats = await owner.GetFromJsonAsync<JsonElement>("/api/chats");
        var otherChats = await other.GetFromJsonAsync<JsonElement>("/api/chats");

        Assert.Equal(1, ownerChats.GetArrayLength());
        Assert.Equal(0, otherChats.GetArrayLength());
    }

    [Fact]
    public async Task SendMessage_ChatOfAnotherUser_ReturnsNotFound()
    {
        var (owner, other) = await TwoUsersAsync();
        var chatId = await CreateChatAsync(owner);

        var response = await other.PostAsJsonAsync($"/api/chats/{chatId}/messages", new { content = "hi" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Flow_ChatOfAnotherUser_CannotBeReadOrChanged()
    {
        var (owner, other) = await TwoUsersAsync();
        var chatId = await CreateChatAsync(owner);

        var read = await other.GetAsync($"/api/chats/{chatId}/flow");
        var save = await other.PutAsJsonAsync($"/api/chats/{chatId}/flow", new { nodes = Array.Empty<object>(), edges = Array.Empty<object>() });

        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, save.StatusCode);
    }

    [Fact]
    public async Task RenameAndDelete_ChatOfAnotherUser_ReturnsNotFoundAndChangesNothing()
    {
        var (owner, other) = await TwoUsersAsync();
        var chatId = await CreateChatAsync(owner);

        var rename = await other.PutAsJsonAsync($"/api/chats/{chatId}", new { title = "Stolen" });
        var delete = await other.DeleteAsync($"/api/chats/{chatId}");
        var chat = await owner.GetFromJsonAsync<JsonElement>($"/api/chats/{chatId}");

        Assert.Equal(HttpStatusCode.NotFound, rename.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal("Planning", chat.GetProperty("title").GetString());
    }

    [Fact]
    public async Task RenameAndDelete_OwnChat_Works()
    {
        var (owner, _) = await TwoUsersAsync();
        var chatId = await CreateChatAsync(owner);

        var rename = await owner.PutAsJsonAsync($"/api/chats/{chatId}", new { title = "Renamed" });
        var renamed = await owner.GetFromJsonAsync<JsonElement>($"/api/chats/{chatId}");
        var delete = await owner.DeleteAsync($"/api/chats/{chatId}");
        var gone = await owner.GetAsync($"/api/chats/{chatId}");

        Assert.Equal(HttpStatusCode.NoContent, rename.StatusCode);
        Assert.Equal("Renamed", renamed.GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Rename_BlankTitle_IsRejected()
    {
        var (owner, _) = await TwoUsersAsync();
        var chatId = await CreateChatAsync(owner);

        var response = await owner.PutAsJsonAsync($"/api/chats/{chatId}", new { title = "  " });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SendMessage_OwnChat_Works()
    {
        var (owner, _) = await TwoUsersAsync();
        var chatId = await CreateChatAsync(owner);

        var response = await owner.PostAsJsonAsync($"/api/chats/{chatId}/messages", new { content = "hi" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Post_WithoutTheRequiredHeader_IsRejected()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "admin@example.com", password = Password });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_MoreThanTenAttemptsInAMinute_IsRateLimited()
    {
        var client = _factory.CreateApiClient();
        HttpStatusCode last = default;

        for (var attempt = 0; attempt < 11; attempt++)
        {
            var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "x@example.com", password = Password });
            last = response.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }

    [Fact]
    public async Task SendMessage_MoreThanTwentyInAMinute_IsRateLimited()
    {
        var (owner, _) = await TwoUsersAsync();
        var chatId = await CreateChatAsync(owner);
        HttpStatusCode last = default;

        for (var attempt = 0; attempt < 21; attempt++)
        {
            var response = await owner.PostAsJsonAsync($"/api/chats/{chatId}/messages", new { content = "hi" });
            last = response.StatusCode;
        }

        Assert.Equal(HttpStatusCode.TooManyRequests, last);
    }

    [Fact]
    public async Task AuditLog_AdminActions_AreRecordedAndOnlyAdminsCanRead()
    {
        var (admin, member) = await TwoUsersAsync();
        await CreateChatAsync(admin);
        await admin.PostAsJsonAsync("/api/chats", new { title = "Second" });

        var asAdmin = await admin.GetStringAsync("/api/audit-log");
        var asMember = await member.GetAsync("/api/audit-log");

        Assert.Contains("InvitationAccepted", asAdmin);
        Assert.Contains("ChatCreated", asAdmin);
        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
    }

    private async Task<(HttpClient Admin, HttpClient Member)> TwoUsersAsync()
    {
        var admin = await _factory.CreateSignedInAdminAsync(Password);

        var invitation = await admin.PostAsJsonAsync("/api/invitations", new { email = "member@example.com", role = "Member" });
        var token = (await invitation.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString();
        var member = _factory.CreateApiClient();
        (await member.PostAsJsonAsync("/api/invitations/accept", new { token, password = Password }))
            .EnsureSuccessStatusCode();

        return (admin, member);
    }

    private static async Task<Guid> CreateChatAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/chats", new { title = "Planning" });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
    }
}
