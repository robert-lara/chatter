using Chatter.Application.Security;
using Chatter.Application.TwoFactor;
using Chatter.Application.Users;
using Chatter.Domain.Users;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Chatter.Api.ErrorHandling;

public sealed class AccountExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var status = exception switch
        {
            InvalidCredentialsException => StatusCodes.Status401Unauthorized,
            NotSignedInException => StatusCodes.Status401Unauthorized,
            InvalidTwoFactorCodeException => StatusCodes.Status401Unauthorized,
            TwoFactorRequiredException => StatusCodes.Status409Conflict,
            AccountLockedException => StatusCodes.Status423Locked,
            ForbiddenException => StatusCodes.Status403Forbidden,
            UserNotFoundException => StatusCodes.Status404NotFound,
            LastAdministratorException => StatusCodes.Status409Conflict,
            InvitationNotUsableException => StatusCodes.Status400BadRequest,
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
