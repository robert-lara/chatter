using System.Security.Claims;
using System.Threading.RateLimiting;

namespace Chatter.Api.Security;

public static class RateLimitRegistration
{
    private const int SignInAttemptsPerMinute = 10;
    private const int MessagesPerMinute = 20;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
    {
        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(RateLimitPolicies.SignIn, context =>
                PerMinute(context.Connection.RemoteIpAddress?.ToString(), SignInAttemptsPerMinute));
            options.AddPolicy(RateLimitPolicies.Messages, context =>
                PerMinute(
                    context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? context.Connection.RemoteIpAddress?.ToString(),
                    MessagesPerMinute));
        });
    }

    private static RateLimitPartition<string> PerMinute(string? key, int permitLimit)
    {
        return RateLimitPartition.GetFixedWindowLimiter(
            key ?? string.Empty,
            _ => new FixedWindowRateLimiterOptions { PermitLimit = permitLimit, Window = Window });
    }
}
