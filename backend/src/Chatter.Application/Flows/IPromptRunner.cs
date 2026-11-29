namespace Chatter.Application.Flows;

public interface IPromptRunner
{
    Task<string> RunAsync(PromptRequest request, CancellationToken cancellationToken);
}
