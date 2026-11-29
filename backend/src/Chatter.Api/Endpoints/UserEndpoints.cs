using Chatter.Api.Contracts;
using Chatter.Api.Security;
using Chatter.Application.Abstractions;
using Chatter.Application.Users;

namespace Chatter.Api.Endpoints;

public static class UserEndpoints
{
    private const string UsersRoute = "/api/users";
    private const string UserRoute = "/api/users/{userId:guid}";

    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapGet(UsersRoute, ListUsersAsync).RequireAuthorization(AuthorizationPolicies.Admin);
        routes.MapPut($"{UserRoute}/role", ChangeRoleAsync).RequireAuthorization(AuthorizationPolicies.Admin);
        routes.MapPut($"{UserRoute}/active", SetActiveAsync).RequireAuthorization(AuthorizationPolicies.Admin);
        return routes;
    }

    private static async Task<IResult> ListUsersAsync(
        IQueryHandler<ListUsersQuery, IReadOnlyList<UserDto>> handler,
        CancellationToken cancellationToken)
    {
        var users = await handler.HandleAsync(new ListUsersQuery(), cancellationToken);
        return Results.Ok(users.Select(AuthEndpoints.ToResponse));
    }

    private static async Task<IResult> ChangeRoleAsync(
        Guid userId,
        ChangeUserRoleRequest request,
        ICommandHandler<ChangeUserRoleCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new ChangeUserRoleCommand(userId, request.Role), cancellationToken);
        return Results.NoContent();
    }

    private static async Task<IResult> SetActiveAsync(
        Guid userId,
        SetUserActiveRequest request,
        ICommandHandler<SetUserActiveCommand, Unit> handler,
        CancellationToken cancellationToken)
    {
        await handler.HandleAsync(new SetUserActiveCommand(userId, request.IsActive), cancellationToken);
        return Results.NoContent();
    }
}
