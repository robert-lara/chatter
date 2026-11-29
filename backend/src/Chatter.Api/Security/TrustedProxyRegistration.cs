using Microsoft.AspNetCore.HttpOverrides;

namespace Chatter.Api.Security;

public static class TrustedProxyRegistration
{
    public static IServiceCollection AddTrustedProxyHeaders(this IServiceCollection services)
    {
        return services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Clear();
            options.KnownProxies.Clear();
        });
    }
}
