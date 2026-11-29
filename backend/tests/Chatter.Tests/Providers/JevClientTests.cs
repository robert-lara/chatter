using System.Net;
using System.Text.Json;
using Chatter.Application.Providers;
using Chatter.Infrastructure.Providers;

namespace Chatter.Tests.Providers;

public sealed class JevClientTests
{
    private const string ChoiceReply =
        """{"model":"jev-latest","answers":{"answer":{"type":"choice","choice":"sad","confidence":0.9,"probabilities":{"happy":0.1,"sad":0.9}}},"usage":{"input_tokens":10,"output_tokens":1}}""";

    private static readonly ProviderOptions Options = new();

    [Fact]
    public async Task ChooseAsync_ChoiceReply_ReturnsTheTopChoice()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, ChoiceReply);

        var answer = await CreateClient(handler).ChooseAsync("jev-key", "Mood?", "I cried", ["happy", "sad"], CancellationToken.None);

        Assert.Equal("sad", answer);
    }

    [Fact]
    public async Task ChooseAsync_SendsBearerKeyAndChoiceQuestionInTheDocumentedShape()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, ChoiceReply);

        await CreateClient(handler).ChooseAsync("jev-key", "Mood?", "I cried", ["happy", "sad"], CancellationToken.None);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("https://api.typesafe.test/v1/systemone", request.RequestUri!.ToString());
        Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
        Assert.Equal("jev-key", request.Headers.Authorization.Parameter);
        using var body = JsonDocument.Parse(handler.Bodies[0]);
        Assert.Equal("jev-latest", body.RootElement.GetProperty("model").GetString());
        Assert.Equal("I cried", body.RootElement.GetProperty("state").GetString());
        var question = body.RootElement.GetProperty("questions").GetProperty("answer");
        Assert.Equal("choice", question.GetProperty("type").GetString());
        Assert.Equal("Mood?", question.GetProperty("instructions").GetString());
        var options = question.GetProperty("criteria").EnumerateObject().Select(property => property.Name);
        Assert.Equal(new[] { "happy", "sad" }, options);
    }

    [Fact]
    public async Task ChooseAsync_ValidationError_ThrowsProviderCallFailedWithTheDetail()
    {
        var handler = new StubHttpMessageHandler(
            HttpStatusCode.UnprocessableEntity,
            """{"detail":[{"loc":["body","state"],"msg":"Field required","type":"missing"}]}""");

        var exception = await Assert.ThrowsAsync<ProviderCallFailedException>(
            () => CreateClient(handler).ChooseAsync("k", "q", "i", ["a", "b"], CancellationToken.None));

        Assert.Contains("422", exception.Message);
        Assert.Contains("Field required", exception.Message);
    }

    [Fact]
    public async Task ChooseAsync_AuthenticationError_ThrowsProviderCallFailedWithTheMessageOnly()
    {
        var handler = new StubHttpMessageHandler(
            HttpStatusCode.Unauthorized,
            """{"error_type":"authentication_error","message":"Cannot authenticate with the server."}""");

        var exception = await Assert.ThrowsAsync<ProviderCallFailedException>(
            () => CreateClient(handler).ChooseAsync("k", "q", "i", ["a", "b"], CancellationToken.None));

        Assert.Equal("The Jev request failed: 401 Cannot authenticate with the server.", exception.Message);
    }

    [Fact]
    public async Task ChooseAsync_ReplyWithoutChoice_ThrowsProviderCallFailed()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.OK, """{"model":"jev-latest","answers":{}}""");

        await Assert.ThrowsAsync<ProviderCallFailedException>(
            () => CreateClient(handler).ChooseAsync("k", "q", "i", ["a", "b"], CancellationToken.None));
    }

    [Fact]
    public async Task ChooseAsync_TimesOut_ThrowsProviderTimeout()
    {
        var handler = new StubHttpMessageHandler((_, _) => throw new TaskCanceledException("timeout"));

        await Assert.ThrowsAsync<ProviderTimeoutException>(
            () => CreateClient(handler).ChooseAsync("k", "q", "i", ["a", "b"], CancellationToken.None));
    }

    private static JevClient CreateClient(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://api.typesafe.test") };
        return new JevClient(httpClient, Options);
    }
}
