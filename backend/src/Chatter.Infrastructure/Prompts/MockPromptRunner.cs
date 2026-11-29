using Chatter.Application.Flows;

namespace Chatter.Infrastructure.Prompts;

public sealed class MockPromptRunner : IPromptRunner
{
    public Task<string> RunAsync(PromptRequest request, CancellationToken cancellationToken)
    {
        return Task.FromResult($"[mock reply] {request.Instructions} | {request.Input}");
    }
}
