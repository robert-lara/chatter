using Chatter.Application.Flows;

namespace Chatter.Tests.Flows;

public sealed class RecordingPromptRunner : IPromptRunner
{
    private readonly List<PromptRequest> _requests = new();

    public IReadOnlyList<PromptRequest> Requests => _requests;

    public Task<string> RunAsync(PromptRequest request, CancellationToken cancellationToken)
    {
        _requests.Add(request);
        return Task.FromResult($"reply to <{request.Input}> under <{request.Instructions}>");
    }
}
