using System.Diagnostics;
using System.Security.Claims;

namespace Chatter.Api.Observability;

public sealed class RequestLogMiddleware
{
    private const string HealthPathPrefix = "/api/health";
    private const string InvitationPathPrefix = "/invite/";
    private const string Redacted = "/invite/[redacted]";

    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLogMiddleware> _logger;

    public RequestLogMiddleware(RequestDelegate next, ILogger<RequestLogMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var started = Stopwatch.GetTimestamp();
        var path = SafePath(context.Request.Path);

        try
        {
            await _next(context);
        }
        finally
        {
            Log(context, path, Stopwatch.GetElapsedTime(started));
        }
    }

    private void Log(HttpContext context, string path, TimeSpan elapsed)
    {
        if (path.StartsWith(HealthPathPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        _logger.LogInformation(
            "HTTP {Method} {Path} answered {StatusCode} in {ElapsedMilliseconds} ms for user {UserId}",
            context.Request.Method,
            path,
            context.Response.StatusCode,
            (int)elapsed.TotalMilliseconds,
            context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous");
    }

    private static string SafePath(PathString path)
    {
        var text = (path.Value ?? string.Empty).Replace('\r', '_').Replace('\n', '_');

        if (text.StartsWith(InvitationPathPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return Redacted;
        }

        return string.Concat(text.Select(character => char.IsControl(character) ? '_' : character));
    }
}
