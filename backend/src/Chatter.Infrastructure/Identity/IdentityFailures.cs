using Chatter.Application.Validation;
using Microsoft.AspNetCore.Identity;

namespace Chatter.Infrastructure.Identity;

internal static class IdentityFailures
{
    private const string PasswordMismatchCode = "PasswordMismatch";
    private const string PasswordCodePrefix = "Password";
    private const string CurrentPasswordField = "CurrentPassword";
    private const string InvalidTokenCode = "InvalidToken";
    private const string TokenField = "Token";
    private const string EmailField = "Email";

    public static void ThrowIfFailed(this IdentityResult result, string passwordField)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = result.Errors
            .Select(error => new ValidationError(FieldFor(error.Code, passwordField), error.Description))
            .ToList();

        throw new ValidationFailedException(errors);
    }

    private static string FieldFor(string code, string passwordField)
    {
        if (code == PasswordMismatchCode)
        {
            return CurrentPasswordField;
        }

        if (code == InvalidTokenCode)
        {
            return TokenField;
        }

        return code.StartsWith(PasswordCodePrefix, StringComparison.Ordinal) ? passwordField : EmailField;
    }
}
