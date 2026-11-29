using System.Net;
using System.Text.Json;
using Chatter.Application.Flows;
using Chatter.Application.Providers;
using Chatter.Domain.Chats;
using Chatter.Infrastructure.Providers;

namespace Chatter.Tests.Providers;

public sealed class AnthropicClientTests
{
    private static readonly AnthropicCredentials Credentials = new("sk-ant-test", "claude-test-model");
    private static readonly ProviderOptions Options = new();

    [Fact]
    public async Task CompleteAsync_SuccessfulReply_ReturnsTheTextBlocksJoined()
    {
        var handler = new StubHttpMessageHandler(
            HttpStatusCode.OK,
            """{"content":[{"type":"text","text":"Hello "},{"type":"text","text":"there"}]}""");

        var reply = await CreateClient(handler).CompleteAsync(Credentials, "Be brief", "hi", [], CancellationToken.None);

        Assert.Equal("Hello there", reply);
    }

    [Fact]
    public async Task CompleteAsync_SendsKeyVersionModelSystemAndUserText()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{"content":[{"type":"text","text":"ok"}]}""");

        await CreateClient(handler).CompleteAsync(Credentials, "Be brief", "hi", [], CancellationToken.None);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("https://api.anthropic.test/v1/messages", request.RequestUri!.ToString());
        Assert.Equal("sk-ant-test", request.Headers.GetValues("x-api-key").Single());
        Assert.Equal(Options.AnthropicVersion, request.Headers.GetValues("anthropic-version").Single());
        using var body = JsonDocument.Parse(handler.Bodies[0]);
        Assert.Equal("claude-test-model", body.RootElement.GetProperty("model").GetString());
        Assert.Equal("Be brief", body.RootElement.GetProperty("system").GetString());
        var message = body.RootElement.GetProperty("messages")[0];
        Assert.Equal("user", message.GetProperty("role").GetString());
        Assert.Equal("hi", message.GetProperty("content").GetString());
    }

    [Fact]
    public async Task ChooseAsync_StructuredReply_ReturnsTheChosenAnswer()
    {
        var handler = new StubHttpMessageHandler(
            HttpStatusCode.OK,
            """{"content":[{"type":"text","text":"{\"answer\":\"sad\"}"}]}""");

        var answer = await CreateClient(handler).ChooseAsync(
            Credentials,
            "Mood?",
            "I cried",
            ["happy", "sad"],
            CancellationToken.None);

        Assert.Equal("sad", answer);
    }

    [Fact]
    public async Task ChooseAsync_ReplyThatIsNotTheExpectedJson_ThrowsProviderCallFailed()
    {
        var handler = new StubHttpMessageHandler(
            HttpStatusCode.OK,
            """{"content":[{"type":"text","text":"sad, I think"}]}""");

        await Assert.ThrowsAsync<ProviderCallFailedException>(
            () => CreateClient(handler).ChooseAsync(Credentials, "Mood?", "x", ["happy", "sad"], CancellationToken.None));
    }

    [Fact]
    public async Task ChooseAsync_RequestsAJsonSchemaRestrictedToTheAnswersWithoutForcingATool()
    {
        var handler = new StubHttpMessageHandler(
            HttpStatusCode.OK,
            """{"content":[{"type":"text","text":"{\"answer\":\"happy\"}"}]}""");

        await CreateClient(handler).ChooseAsync(Credentials, "Mood?", "yay", ["happy", "sad"], CancellationToken.None);

        using var body = JsonDocument.Parse(handler.Bodies[0]);
        Assert.False(body.RootElement.TryGetProperty("tool_choice", out _));
        var format = body.RootElement.GetProperty("output_config").GetProperty("format");
        Assert.Equal("json_schema", format.GetProperty("type").GetString());
        var schema = format.GetProperty("schema");
        Assert.False(schema.GetProperty("additionalProperties").GetBoolean());
        var allowed = schema
            .GetProperty("properties")
            .GetProperty("answer")
            .GetProperty("enum")
            .EnumerateArray()
            .Select(element => element.GetString());
        Assert.Equal(new[] { "happy", "sad" }, allowed);
        Assert.Contains("Mood?", body.RootElement.GetProperty("messages")[0].GetProperty("content").GetString());
    }

    [Fact]
    public async Task CompleteAsync_ErrorStatus_ThrowsProviderCallFailedWithTheApiMessage()
    {
        var handler = new StubHttpMessageHandler(
            HttpStatusCode.Unauthorized,
            """{"type":"error","error":{"type":"authentication_error","message":"invalid x-api-key"}}""");

        var exception = await Assert.ThrowsAsync<ProviderCallFailedException>(
            () => CreateClient(handler).CompleteAsync(Credentials, "s", "i", [], CancellationToken.None));

        Assert.Contains("401", exception.Message);
        Assert.Contains("invalid x-api-key", exception.Message);
    }

    [Fact]
    public async Task CompleteAsync_HttpClientTimesOut_ThrowsProviderTimeout()
    {
        var handler = new StubHttpMessageHandler((_, _) => throw new TaskCanceledException("timeout"));

        await Assert.ThrowsAsync<ProviderTimeoutException>(
            () => CreateClient(handler).CompleteAsync(Credentials, "s", "i", [], CancellationToken.None));
    }

    [Fact]
    public async Task CompleteAsync_CallerCancels_PropagatesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var handler = new StubHttpMessageHandler((_, token) =>
        {
            cancellation.Cancel();
            token.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage());
        });

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => CreateClient(handler).CompleteAsync(Credentials, "s", "i", [], cancellation.Token));
    }

    [Fact]
    public async Task CompleteAsync_ConnectionFails_ThrowsProviderCallFailed()
    {
        var handler = new StubHttpMessageHandler((_, _) => throw new HttpRequestException("no route"));

        var exception = await Assert.ThrowsAsync<ProviderCallFailedException>(
            () => CreateClient(handler).CompleteAsync(Credentials, "s", "i", [], CancellationToken.None));

        Assert.Contains("no route", exception.Message);
    }

    private static AnthropicClient CreateClient(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.anthropic.test") };
        return new AnthropicClient(httpClient, Options);
    }

    [Fact]
    public async Task CompleteAsync_WithHistory_SendsEarlierTurnsBeforeTheNewMessage()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{"content":[{"type":"text","text":"ok"}]}""");
        var history = new[]
        {
            new ConversationTurn(MessageRole.User, "my name is Sam"),
            new ConversationTurn(MessageRole.Assistant, "hello Sam"),
        };

        await CreateClient(handler).CompleteAsync(Credentials, "s", "what is my name?", history, CancellationToken.None);

        var messages = JsonDocument.Parse(Assert.Single(handler.Bodies)).RootElement.GetProperty("messages");
        Assert.Equal(new[] { "user", "assistant", "user" }, messages.EnumerateArray().Select(message => message.GetProperty("role").GetString()));
        Assert.Equal("what is my name?", messages[2].GetProperty("content").GetString());
    }

    [Fact]
    public async Task CompleteAsync_HistoryThatDoesNotAlternate_IsCleanedUpSoTheProviderAcceptsIt()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{"content":[{"type":"text","text":"ok"}]}""");
        var history = new[]
        {
            new ConversationTurn(MessageRole.Assistant, "stray reply"),
            new ConversationTurn(MessageRole.User, "first"),
            new ConversationTurn(MessageRole.User, "second"),
        };

        await CreateClient(handler).CompleteAsync(Credentials, "s", "third", history, CancellationToken.None);

        var messages = JsonDocument.Parse(Assert.Single(handler.Bodies)).RootElement.GetProperty("messages");
        var only = Assert.Single(messages.EnumerateArray());
        Assert.Equal("user", only.GetProperty("role").GetString());
        Assert.Equal("first\n\nsecond\n\nthird", only.GetProperty("content").GetString());
    }
}
