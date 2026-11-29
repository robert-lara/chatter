using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Chatter.Api.ErrorHandling;

public sealed class BadRequestExceptionHandler : IExceptionHandler
{
    private const string Title = "The request could not be read.";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not BadHttpRequestException badRequest)
        {
            return false;
        }

        httpContext.Response.StatusCode = badRequest.StatusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails
            {
                Status = badRequest.StatusCode,
                Title = Title,
            },
            cancellationToken);
        return true;
    }
}
