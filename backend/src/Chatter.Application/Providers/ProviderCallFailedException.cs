namespace Chatter.Application.Providers;

public sealed class ProviderCallFailedException : Exception
{
    public ProviderCallFailedException(string provider, string detail)
        : base($"The {provider} request failed: {detail}")
    {
    }
}
