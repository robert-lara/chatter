using Chatter.Api.Contracts;
using Chatter.Api.Security;
using Chatter.Application.Abstractions;
using Chatter.Application.Users;

namespace Chatter.Api.Endpoints;

public static class AuthEndpoints
{
    private const string AuthRoute = "/api/auth";

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost($"{AuthRoute}/login", LoginAsync).AllowAnonymous().RequireRateLimiting(RateLimitPolicies.SignIn);
        routes.MapPost($"{AuthRoute}/logout", LogoutAsync).AllowAnonymous();
        routes.MapPost($"{AuthRoute}/forgot-password", ForgotPasswordAsync)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.SignIn);
        routes.MapPost($"{AuthRoute}/reset-password", ResetPasswordAsync)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.SignIn);
        routes.MapPost($"{AuthRoute}/login/two-factor", CompleteTwoFactorAsync)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.SignIn);
        routes.MapPost($"{AuthRoute}/login/recovery-code", CompleteRecoveryCodeAsync)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.SignIn);
        routes.MapGet($"{AuthRoute}/me", GetCurrentUserAsync).RequireAuthorization(AuthorizationPolicies.SignedIn);
        routes.MapPut($"{AuthRoute}/password", ChangePasswordAsync);
        return routes;
    }

    public static UserResponse ToResponse(UserDto user)
    {
        return new UserResponse(
            user.Id,
            user.Email,
            user.Role.ToString(),
            user.IsActive,
            user.IsTwoFactorEnabled,
            user.CreatedAtUtc);
    }

    private static async Task<IResult> LoginAsync(
        LoginRequest request,
        ICommandHandler<LoginCommand, LoginResultDto> handler,
        CancellationToken cancellationToken)
    {
        var command = new LoginCommand(request.Email ?? string.Empty, request.Password ?? string.Empty);
        var result = await handler.HandleAsync(command, cancellationToken);
        return Results.Ok(result.RequiresTwoFactor
            ? new LoginResponse(true, null)
            : new LoginResponse(false, ToResponse(result.User)));
    }

    private static async Task<IResult> CompleteTwoFactorAsync(
        TwoFactorCodeRequest request,
        ICommandHandler<CompleteTwoFactorLoginCommand, UserDto> handler,
        CancellationToken cancellationToken)
    {
        var user = await handler.HandleAsync(new CompleteTwoFactorLoginCommand(request.Code ?? string.Empty), cancellationToken);
        return Results.Ok(new LoginResponse(false, ToResponse(user)));
    }

    private static async Task<IResult> CompleteRecoveryCodeAsync(
        TwoFactorCodeRequest request,
        ICommandHandler<CompleteRecoveryCodeLoginCommand, UserDto> handler,
        CancellationToken cancellationToken)
    {
        var user = await handler.HandleAsync(new CompleteRecoveryCodeLoginCommand(request.Code ?? string.Empty), cancellationToken);
        return Results.Ok(new LoginResponse(false, ToResponse(user)));
    }

    private static async Task<IResult> LogoutAsync(
        ICommandHandler<LogoutCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new LogoutCommand(), cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> GetCurrentUserAsync(
        IQueryHandler<GetCurrentUserQuery, CurrentUserDto> handler,
        CancellationToken cancellationToken)
    {
        var current = await handler.HandleAsync(new GetCurrentUserQuery(), cancellationToken);
        var user = current.User;
        return Results.Ok(new CurrentUserResponse(
            user.Id,
            user.Email,
            user.Role.ToString(),
            user.IsActive,
            user.IsTwoFactorEnabled,
            user.CreatedAtUtc,
            current.RequiresTwoFactorSetup));
    }

    private static async Task<IResult> ChangePasswordAsync(
        ChangePasswordRequest request,
        ICommandHandler<ChangeOwnPasswordCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        var command = new ChangeOwnPasswordCommand(
            request.CurrentPassword ?? string.Empty,
            request.NewPassword ?? string.Empty);
        await handler.HandleAsync(command, cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> ForgotPasswordAsync(
        ForgotPasswordRequest request,
        ICommandHandler<RequestPasswordResetCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new RequestPasswordResetCommand(request.Email ?? string.Empty), cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> ResetPasswordAsync(
        ResetPasswordRequest request,
        ICommandHandler<ResetPasswordCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        var command = new ResetPasswordCommand(
            request.Email ?? string.Empty,
            request.Token ?? string.Empty,
            request.NewPassword ?? string.Empty);
        await handler.HandleAsync(command, cancellationToken);
        return Results.NoContent();
    }
}
