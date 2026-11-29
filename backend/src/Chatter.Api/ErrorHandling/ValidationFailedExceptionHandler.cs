using Chatter.Application.Validation;
using Microsoft.AspNetCore.Diagnostics;

namespace Chatter.Api.ErrorHandling;

public sealed class ValidationFailedExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not ValidationFailedException validationFailed)
        {
            return false;
        }

        var errorsByField = validationFailed.Errors
            .GroupBy(error => error.Field)
            .ToDictionary(group => group.Key, group => group.Select(error => error.Message).ToArray());

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(
            new HttpValidationProblemDetails(errorsByField),
            cancellationToken);
        return true;
    }
}
