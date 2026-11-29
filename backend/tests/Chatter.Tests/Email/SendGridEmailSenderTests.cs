using System.Net;
using System.Text.Json;
using Chatter.Application.Email;
using Chatter.Infrastructure.Configuration;
using Chatter.Infrastructure.Email;
using Chatter.Tests.Providers;

namespace Chatter.Tests.Email;

public sealed class SendGridEmailSenderTests
{
    private static readonly SendGridOptions Options = new() { ApiKey = "SG.key", FromEmail = "chat@example.com" };
    private static readonly EmailMessage Message = new("to@example.com", "Hello", "Body text");

    [Fact]
    public async Task SendAsync_Accepted_PostsTheMessageWithTheKey()
    {
        var handler = new StubHttpMessageHandler(HttpStatusCode.Accepted, string.Empty);
        var sender = NewSender(handler);

        await sender.SendAsync(Message, CancellationToken.None);

        var request = Assert.Single(handler.Requests);
        Assert.Equal("/v3/mail/send", request.RequestUri!.AbsolutePath);
        Assert.Equal("Bearer", request.Headers.Authorization!.Scheme);
        Assert.Equal("SG.key", request.Headers.Authorization.Parameter);
        var body = JsonDocument.Parse(Assert.Single(handler.Bodies)).RootElement;
        Assert.Equal("chat@example.com", body.GetProperty("from").GetProperty("email").GetString());
        Assert.Equal("Hello", body.GetProperty("subject").GetString());
        Assert.Equal("to@example.com", body.GetProperty("personalizations")[0].GetProperty("to")[0].GetProperty("email").GetString());
        Assert.Equal("Body text", body.GetProperty("content")[0].GetProperty("value").GetString());
    }

    [Fact]
    public async Task SendAsync_Rejected_ThrowsEmailSendFailedException()
    {
        var sender = NewSender(new StubHttpMessageHandler(HttpStatusCode.Unauthorized, "{}"));

        var exception = await Assert.ThrowsAsync<EmailSendFailedException>(
            () => sender.SendAsync(Message, CancellationToken.None));

        Assert.Contains("401", exception.Message);
    }

    [Fact]
    public async Task SendAsync_NetworkFailure_ThrowsEmailSendFailedException()
    {
        var sender = NewSender(new StubHttpMessageHandler((_, _) => throw new HttpRequestException("no route")));

        await Assert.ThrowsAsync<EmailSendFailedException>(() => sender.SendAsync(Message, CancellationToken.None));
    }

    private static SendGridEmailSender NewSender(HttpMessageHandler handler)
    {
        return new SendGridEmailSender(new HttpClient(handler) { BaseAddress = new Uri("https://api.sendgrid.test") }, Options);
    }
}
