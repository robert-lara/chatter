using Chatter.Application.Flows;
using Chatter.Application.Providers;
using Chatter.Domain.Flows;

namespace Chatter.Infrastructure.Providers;

public sealed class AnthropicConditionEvaluator : IConditionEvaluator
{
    private readonly AnthropicClient _client;
    private readonly AnthropicCredentials _credentials;

    public AnthropicConditionEvaluator(AnthropicClient client, AnthropicCredentials credentials)
    {
        _client = client;
        _credentials = credentials;
    }

    public EvaluatorKind Kind => EvaluatorKind.Anthropic;

    public Task<string> ChooseAnswerAsync(ConditionRequest request, CancellationToken cancellationToken)
    {
        return _client.ChooseAsync(_credentials, request.Question, request.Input, request.Answers, cancellationToken);
    }
}
