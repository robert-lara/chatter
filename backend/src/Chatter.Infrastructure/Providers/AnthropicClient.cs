using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Chatter.Application.Flows;
using Chatter.Application.Providers;
using Chatter.Domain.Chats;

namespace Chatter.Infrastructure.Providers;

public sealed class AnthropicClient
{
    private const string MessagesPath = "/v1/messages";
    private const string AnswerProperty = "answer";
    private const string UserRole = "user";
    private const string AssistantRole = "assistant";
    private const string TurnSeparator = "\n\n";
    private const string ChooseInstructions =
        "You decide which one of the allowed answers best fits the text. Reply only with the chosen answer.";

    private readonly HttpClient _httpClient;
    private readonly ProviderOptions _options;

    public AnthropicClient(HttpClient httpClient, ProviderOptions options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public async Task<string> CompleteAsync(
        AnthropicCredentials credentials,
        string instructions,
        string input,
        IReadOnlyList<ConversationTurn> history,
        CancellationToken cancellationToken)
    {
        var body = BuildBody(credentials.Model, instructions, BuildMessages(history, input));

        using var document = await SendAsync(credentials, body, cancellationToken);

        var text = ReadText(document);
        return text.Length == 0
            ? throw new ProviderCallFailedException(ProviderName.Anthropic, "The reply contained no text.")
            : text;
    }

    public async Task<string> ChooseAsync(
        AnthropicCredentials credentials,
        string question,
        string input,
        IReadOnlyList<string> answers,
        CancellationToken cancellationToken)
    {
        var prompt = $"Question: {question}\n\nText:\n{input}";
        var body = BuildBody(credentials.Model, ChooseInstructions, BuildMessages([], prompt));
        body["output_config"] = new JsonObject
        {
            ["format"] = new JsonObject
            {
                ["type"] = "json_schema",
                ["schema"] = BuildAnswerSchema(answers),
            },
        };

        using var document = await SendAsync(credentials, body, cancellationToken);

        return ReadChosenAnswer(ReadText(document));
    }

    private JsonObject BuildBody(string model, string system, JsonArray messages)
    {
        return new JsonObject
        {
            ["model"] = model,
            ["max_tokens"] = _options.AnthropicMaxTokens,
            ["system"] = system,
            ["messages"] = messages,
        };
    }

    private static JsonArray BuildMessages(IReadOnlyList<ConversationTurn> history, string input)
    {
        var turns = new List<(string Role, string Content)>();

        foreach (var turn in history)
        {
            Append(turns, turn.Role == MessageRole.User ? UserRole : AssistantRole, turn.Content);
        }

        while (turns.Count > 0 && turns[0].Role != UserRole)
        {
            turns.RemoveAt(0);
        }

        Append(turns, UserRole, input);
        return new JsonArray(turns
            .Select(turn => (JsonNode)new JsonObject { ["role"] = turn.Role, ["content"] = turn.Content })
            .ToArray());
    }

    private static void Append(List<(string Role, string Content)> turns, string role, string content)
    {
        if (turns.Count > 0 && turns[^1].Role == role)
        {
            turns[^1] = (role, turns[^1].Content + TurnSeparator + content);
            return;
        }

        turns.Add((role, content));
    }

    private static JsonObject BuildAnswerSchema(IReadOnlyList<string> answers)
    {
        var allowed = new JsonArray();
        foreach (var answer in answers)
        {
            allowed.Add(answer);
        }

        return new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                [AnswerProperty] = new JsonObject { ["type"] = "string", ["enum"] = allowed },
            },
            ["required"] = new JsonArray(AnswerProperty),
            ["additionalProperties"] = false,
        };
    }

    private static string ReadText(JsonDocument document)
    {
        var text = new StringBuilder();
        foreach (var block in document.RootElement.GetProperty("content").EnumerateArray())
        {
            if (block.GetProperty("type").GetString() == "text")
            {
                text.Append(block.GetProperty("text").GetString());
            }
        }

        return text.ToString();
    }

    private static string ReadChosenAnswer(string text)
    {
        try
        {
            using var answerDocument = JsonDocument.Parse(text);
            return answerDocument.RootElement.GetProperty(AnswerProperty).GetString() ?? string.Empty;
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new ProviderCallFailedException(ProviderName.Anthropic, "The reply did not choose an answer.");
        }
    }

    private async Task<JsonDocument> SendAsync(
        AnthropicCredentials credentials,
        JsonObject body,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, MessagesPath)
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json"),
        };
        request.Headers.Add("x-api-key", credentials.ApiKey);
        request.Headers.Add("anthropic-version", _options.AnthropicVersion);

        return await ProviderHttp.SendAsync(_httpClient, request, ProviderName.Anthropic, cancellationToken);
    }
}
