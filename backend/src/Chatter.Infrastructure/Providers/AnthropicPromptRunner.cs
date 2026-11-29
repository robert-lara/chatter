using Chatter.Application.Flows;
using Chatter.Application.Providers;

namespace Chatter.Infrastructure.Providers;

public sealed class AnthropicPromptRunner : IPromptRunner
{
    private readonly AnthropicClient _client;
    private readonly AnthropicCredentials _credentials;

    public AnthropicPromptRunner(AnthropicClient client, AnthropicCredentials credentials)
    {
        _client = client;
        _credentials = credentials;
    }

    public Task<string> RunAsync(PromptRequest request, CancellationToken cancellationToken)
    {
        return _client.CompleteAsync(_credentials, request.Instructions, request.Input, request.History, cancellationToken);
    }
}
