using Chatter.Api.Contracts;
using Chatter.Api.Security;
using Chatter.Application.Abstractions;
using Chatter.Application.TwoFactor;

namespace Chatter.Api.Endpoints;

public static class TwoFactorEndpoints
{
    private const string TwoFactorRoute = "/api/auth/two-factor";

    public static IEndpointRouteBuilder MapTwoFactorEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet(TwoFactorRoute, GetStatusAsync).RequireAuthorization(AuthorizationPolicies.SignedIn);
        routes.MapPost($"{TwoFactorRoute}/setup", BeginSetupAsync).RequireAuthorization(AuthorizationPolicies.SignedIn);
        routes.MapPost($"{TwoFactorRoute}/enable", EnableAsync).RequireAuthorization(AuthorizationPolicies.SignedIn);
        routes.MapPost($"{TwoFactorRoute}/disable", DisableAsync).RequireAuthorization(AuthorizationPolicies.SignedIn);
        return routes;
    }

    private static async Task<IResult> GetStatusAsync(
        IQueryHandler<GetTwoFactorStatusQuery, TwoFactorStatusDto> handler,
        CancellationToken cancellationToken)
    {
        var status = await handler.HandleAsync(new GetTwoFactorStatusQuery(), cancellationToken);
        return Results.Ok(new TwoFactorStatusResponse(status.IsEnabled, status.IsRequired, status.RecoveryCodesLeft));
    }

    private static async Task<IResult> BeginSetupAsync(
        ICommandHandler<BeginTwoFactorSetupCommand, TwoFactorSetupDto> handler,
        CancellationToken cancellationToken)
    {
        var setup = await handler.HandleAsync(new BeginTwoFactorSetupCommand(), cancellationToken);
        return Results.Ok(new TwoFactorSetupResponse(setup.SharedKey, setup.OtpAuthUri));
    }

    private static async Task<IResult> EnableAsync(
        TwoFactorCodeRequest request,
        ICommandHandler<EnableTwoFactorCommand, RecoveryCodesDto> handler,
        CancellationToken cancellationToken)
    {
        var codes = await handler.HandleAsync(new EnableTwoFactorCommand(request.Code ?? string.Empty), cancellationToken);
        return Results.Ok(new RecoveryCodesResponse(codes.Codes));
    }

    private static async Task<IResult> DisableAsync(
        DisableTwoFactorRequest request,
        ICommandHandler<DisableTwoFactorCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new DisableTwoFactorCommand(request.Password ?? string.Empty), cancellationToken);
        return Results.NoContent();
    }
}
