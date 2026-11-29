namespace Chatter.Application.Providers;

public sealed class ProviderTimeoutException : Exception
{
    public ProviderTimeoutException(string provider)
        : base($"The {provider} request took too long and was cancelled.")
    {
    }
}
