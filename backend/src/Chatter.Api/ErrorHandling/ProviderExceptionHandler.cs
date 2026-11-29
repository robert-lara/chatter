using Chatter.Application.Email;
using Chatter.Application.Flows;
using Chatter.Application.Providers;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Chatter.Api.ErrorHandling;

public sealed class ProviderExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var status = exception switch
        {
            MissingApiKeyException => StatusCodes.Status409Conflict,
            ProviderTimeoutException => StatusCodes.Status504GatewayTimeout,
            ProviderCallFailedException => StatusCodes.Status502BadGateway,
            EmailSendFailedException => StatusCodes.Status502BadGateway,
            FlowRunTimedOutException => StatusCodes.Status504GatewayTimeout,
            FlowChangedException => StatusCodes.Status409Conflict,
            UnknownConditionAnswerException => StatusCodes.Status502BadGateway,
            _ => 0,
        };

        if (status == 0)
        {
            return false;
        }

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = exception.Message },
            cancellationToken);
        return true;
    }
}
