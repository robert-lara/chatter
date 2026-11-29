using System.Text.Json;
using Chatter.Application.Providers;

namespace Chatter.Infrastructure.Providers;

internal static class ProviderHttp
{
    private const int MaximumDetailLength = 300;

    public static async Task<JsonDocument> SendAsync(
        HttpClient client,
        HttpRequestMessage request,
        string provider,
        CancellationToken cancellationToken)
    {
        try
        {
            using var response = await client.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new ProviderCallFailedException(provider, $"{(int)response.StatusCode} {DescribeError(body)}");
            }

            return ParseBody(body, provider);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new ProviderTimeoutException(provider);
        }
        catch (HttpRequestException exception)
        {
            throw new ProviderCallFailedException(provider, exception.Message);
        }
    }

    private static JsonDocument ParseBody(string body, string provider)
    {
        try
        {
            return JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            throw new ProviderCallFailedException(provider, "The response was not valid JSON.");
        }
    }

    private static string DescribeError(string body)
    {
        var message = TryReadMessage(body) ?? body;
        var trimmed = message.Trim();

        return trimmed.Length <= MaximumDetailLength ? trimmed : trimmed[..MaximumDetailLength];
    }

    private static string? TryReadMessage(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
            {
                return null;
            }

            if (root.TryGetProperty("error", out var error) && error.TryGetProperty("message", out var message))
            {
                return message.GetString();
            }

            if (root.TryGetProperty("message", out var topLevelMessage) && topLevelMessage.ValueKind == JsonValueKind.String)
            {
                return topLevelMessage.GetString();
            }

            return root.TryGetProperty("detail", out var detail) ? detail.ToString() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
