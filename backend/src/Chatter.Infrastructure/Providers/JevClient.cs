using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using Chatter.Application.Providers;

namespace Chatter.Infrastructure.Providers;

public sealed class JevClient
{
    private const string SystemOnePath = "/v1/systemone";
    private const string QuestionName = "answer";

    private readonly HttpClient _httpClient;
    private readonly ProviderOptions _options;

    public JevClient(HttpClient httpClient, ProviderOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task<string> ChooseAsync(
        string apiKey,
        string question,
        string input,
        IReadOnlyList<string> answers,
        CancellationToken cancellationToken)
    {
        var criteria = new JsonObject();
        foreach (var option in answers)
        {
            criteria[option] = option;
        }

        var body = new JsonObject
        {
            ["model"] = _options.JevModel,
            ["state"] = input,
            ["questions"] = new JsonObject
            {
                [QuestionName] = new JsonObject
                {
                    ["type"] = "choice",
                    ["instructions"] = question,
                    ["criteria"] = criteria,
                },
            },
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, SystemOnePath)
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        using var document = await ProviderHttp.SendAsync(_httpClient, request, ProviderName.Jev, cancellationToken);

        var answersElement = document.RootElement.GetProperty("answers");
        if (!answersElement.TryGetProperty(QuestionName, out var answer) || !answer.TryGetProperty("choice", out var choice))
        {
            throw new ProviderCallFailedException(ProviderName.Jev, "The reply did not contain a choice.");
        }

        return choice.GetString() ?? string.Empty;
    }
}
