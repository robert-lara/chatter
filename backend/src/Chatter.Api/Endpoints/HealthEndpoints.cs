using Chatter.Application.Abstractions;
using Chatter.Application.Health;

namespace Chatter.Api.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet("/api/health", GetHealthAsync).WithName(nameof(GetHealthAsync)).AllowAnonymous();
        routes.MapGet("/api/health/live", GetHealthAsync).AllowAnonymous();
        routes.MapGet("/api/health/ready", GetReadinessAsync).AllowAnonymous();
        return routes;
    }

    private static async Task<IResult> GetHealthAsync(
        IQueryHandler<GetHealthQuery, HealthDto> handler,
        CancellationToken cancellationToken)
    {
        var health = await handler.HandleAsync(new GetHealthQuery(), cancellationToken);
        return Results.Ok(health);
    }

    private static async Task<IResult> GetReadinessAsync(
        IQueryHandler<GetReadinessQuery, ReadinessDto> handler,
        CancellationToken cancellationToken)
    {
        var readiness = await handler.HandleAsync(new GetReadinessQuery(), cancellationToken);
        var body = new HealthDto(readiness.Status);

        return readiness.IsReady ? Results.Ok(body) : Results.Json(body, statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}
