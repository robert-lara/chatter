using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Chatter.Tests.Accounts;

public sealed class ChatSettingsAndFlowRevisionTests : IDisposable
{
    private const string Password = "correct horse battery";

    private readonly ChatterApiFactory _factory = new();

    public void Dispose()
    {
        _factory.Dispose();
    }

    [Fact]
    public async Task History_NewChat_IsOnAndCanBeTurnedOffAndOnAgain()
    {
        var (client, chatId) = await NewChatAsync();

        var initial = await client.GetFromJsonAsync<JsonElement>($"/api/chats/{chatId}");
        var off = await client.PutAsJsonAsync($"/api/chats/{chatId}/history", new { useHistory = false });
        var afterOff = await client.GetFromJsonAsync<JsonElement>($"/api/chats/{chatId}");
        await client.PutAsJsonAsync($"/api/chats/{chatId}/history", new { useHistory = true });
        var afterOn = await client.GetFromJsonAsync<JsonElement>($"/api/chats/{chatId}");

        Assert.True(initial.GetProperty("useHistory").GetBoolean());
        Assert.Equal(HttpStatusCode.NoContent, off.StatusCode);
        Assert.False(afterOff.GetProperty("useHistory").GetBoolean());
        Assert.True(afterOn.GetProperty("useHistory").GetBoolean());
    }

    [Fact]
    public async Task SendMessage_MessageLongerThanTheLimit_IsRejected()
    {
        var (client, chatId) = await NewChatAsync();

        var response = await client.PostAsJsonAsync($"/api/chats/{chatId}/messages", new { content = new string('a', 8001) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SaveFlow_StaleRevision_ReturnsConflictAndFreshRevisionWorks()
    {
        var (client, chatId) = await NewChatAsync();
        var initial = await client.GetFromJsonAsync<JsonElement>($"/api/chats/{chatId}/flow");
        var body = new { revision = 0, nodes = initial.GetProperty("nodes"), edges = initial.GetProperty("edges") };

        var first = await client.PutAsJsonAsync($"/api/chats/{chatId}/flow", body);
        var stale = await client.PutAsJsonAsync($"/api/chats/{chatId}/flow", body);
        var firstRevision = (await first.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("revision").GetInt32();
        var current = await client.GetFromJsonAsync<JsonElement>($"/api/chats/{chatId}/flow");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(1, firstRevision);
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        Assert.Equal(1, current.GetProperty("revision").GetInt32());
    }

    [Fact]
    public async Task SaveFlow_TooManySteps_IsRejected()
    {
        var (client, chatId) = await NewChatAsync();
        var nodes = Enumerable.Range(0, 51).Select(index => new
        {
            id = Guid.NewGuid(),
            kind = "AddPrompt",
            promptText = $"Step {index}",
            x = 0,
            y = 0,
            answers = Array.Empty<string>(),
            evaluator = "Anthropic",
        }).ToList();

        var response = await client.PutAsJsonAsync(
            $"/api/chats/{chatId}/flow",
            new { revision = 0, nodes, edges = Array.Empty<object>() });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<(HttpClient Client, Guid ChatId)> NewChatAsync()
    {
        var client = await _factory.CreateSignedInAdminAsync(Password);
        var response = await client.PostAsJsonAsync("/api/chats", new { title = "Planning" });
        response.EnsureSuccessStatusCode();
        var chatId = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        return (client, chatId);
    }
}
