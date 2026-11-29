using Chatter.Application.Flows;
using Chatter.Application.Providers;
using Chatter.Domain.Flows;

namespace Chatter.Infrastructure.Providers;

public sealed class JevConditionEvaluator : IConditionEvaluator
{
    private readonly JevClient _client;
    private readonly JevCredentials _credentials;

    public JevConditionEvaluator(JevClient client, JevCredentials credentials)
    {
        _client = client;
        _credentials = credentials;
    }

    public EvaluatorKind Kind => EvaluatorKind.Jev;

    public Task<string> ChooseAnswerAsync(ConditionRequest request, CancellationToken cancellationToken)
    {
        if (_credentials.ApiKey.Length == 0)
        {
            throw new MissingApiKeyException(ProviderName.Jev);
        }

        return _client.ChooseAsync(_credentials.ApiKey, request.Question, request.Input, request.Answers, cancellationToken);
    }
}
