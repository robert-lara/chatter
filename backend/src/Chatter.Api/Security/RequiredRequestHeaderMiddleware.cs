using Microsoft.AspNetCore.Mvc;

namespace Chatter.Api.Security;

public sealed class RequiredRequestHeaderMiddleware
{
    private const string Title = "The request is missing a required header.";
    private const string ApiPathPrefix = "/api";

    private readonly RequestDelegate _next;

    public RequiredRequestHeaderMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (ChangesData(context.Request) && !HasRequiredHeader(context.Request))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(
                new ProblemDetails { Status = StatusCodes.Status400BadRequest, Title = Title });
            return;
        }

        await _next(context);
    }

    private static bool ChangesData(HttpRequest request)
    {
        var isApiRequest = request.Path.StartsWithSegments(ApiPathPrefix);
        var isReadOnly = HttpMethods.IsGet(request.Method)
            || HttpMethods.IsHead(request.Method)
            || HttpMethods.IsOptions(request.Method);

        return isApiRequest && !isReadOnly;
    }

    private static bool HasRequiredHeader(HttpRequest request)
    {
        return request.Headers[RequestHeaderRequirement.HeaderName] == RequestHeaderRequirement.HeaderValue;
    }
}
