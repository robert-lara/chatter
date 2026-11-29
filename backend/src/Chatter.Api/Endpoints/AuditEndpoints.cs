using Chatter.Api.Contracts;
using Chatter.Api.Security;
using Chatter.Application.Abstractions;
using Chatter.Application.Audit;

namespace Chatter.Api.Endpoints;

public static class AuditEndpoints
{
    private const string AuditLogRoute = "/api/audit-log";

    public static IEndpointRouteBuilder MapAuditEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet(AuditLogRoute, ListAuditLogAsync).RequireAuthorization(AuthorizationPolicies.Admin);
        return routes;
    }

    private static async Task<IResult> ListAuditLogAsync(
        IQueryHandler<ListAuditLogQuery, IReadOnlyList<AuditEntryDto>> handler,
        CancellationToken cancellationToken)
    {
        var entries = await handler.HandleAsync(new ListAuditLogQuery(), cancellationToken);
        return Results.Ok(entries.Select(entry =>
            new AuditEntryResponse(entry.Id, entry.Action, entry.Actor, entry.Subject, entry.OccurredAtUtc)));
    }
}
