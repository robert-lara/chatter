using Chatter.Domain.Flows;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Chatter.Api.ErrorHandling;

public sealed class InvalidFlowExceptionHandler : IExceptionHandler
{
    private const string FlowField = "Flow";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not InvalidFlowException invalidFlow)
        {
            return false;
        }

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(
            new HttpValidationProblemDetails(
                new Dictionary<string, string[]> { [FlowField] = invalidFlow.Problems.ToArray() }),
            cancellationToken);
        return true;
    }
}
