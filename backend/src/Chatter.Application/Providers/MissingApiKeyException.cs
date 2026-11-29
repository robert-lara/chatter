namespace Chatter.Application.Providers;

public sealed class MissingApiKeyException : Exception
{
    public MissingApiKeyException(string provider)
        : base($"The {provider} API key is not set. Add it on the settings page.")
    {
    }
}
