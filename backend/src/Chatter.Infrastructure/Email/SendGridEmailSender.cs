using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using Chatter.Application.Email;
using Chatter.Infrastructure.Configuration;

namespace Chatter.Infrastructure.Email;

public sealed class SendGridEmailSender : IEmailSender
{
    private const string SendPath = "/v3/mail/send";
    private const string PlainText = "text/plain";

    private readonly HttpClient _httpClient;
    private readonly SendGridOptions _options;

    public SendGridEmailSender(HttpClient httpClient, SendGridOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
    {
        var body = new JsonObject
        {
            ["personalizations"] = new JsonArray(new JsonObject
            {
                ["to"] = new JsonArray(new JsonObject { ["email"] = message.To }),
            }),
            ["from"] = new JsonObject { ["email"] = _options.FromEmail },
            ["subject"] = message.Subject,
            ["content"] = new JsonArray(new JsonObject { ["type"] = PlainText, ["value"] = message.Body }),
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, SendPath)
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _options.ApiKey);

        await SendRequestAsync(request, cancellationToken);
    }

    private async Task SendRequestAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await _httpClient.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new EmailSendFailedException($"SendGrid answered {(int)response.StatusCode}.");
            }
        }
        catch (HttpRequestException exception)
        {
            throw new EmailSendFailedException(exception.Message);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new EmailSendFailedException("SendGrid took too long to answer.");
        }
    }
}
