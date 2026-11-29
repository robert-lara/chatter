using Chatter.Api.Contracts;
using Chatter.Api.Security;
using Chatter.Application.Abstractions;
using Chatter.Application.Invitations;
using Chatter.Application.Users;

namespace Chatter.Api.Endpoints;

public static class InvitationEndpoints
{
    private const string InvitationsRoute = "/api/invitations";

    public static IEndpointRouteBuilder MapInvitationEndpoints(this IEndpointRouteBuilder routes)
    {
        routes.MapPost(InvitationsRoute, CreateInvitationAsync).RequireAuthorization(AuthorizationPolicies.Admin);
        routes.MapPost($"{InvitationsRoute}/accept", AcceptInvitationAsync)
            .AllowAnonymous()
            .RequireRateLimiting(RateLimitPolicies.SignIn);
        return routes;
    }

    private static async Task<IResult> CreateInvitationAsync(
        CreateInvitationRequest request,
        ICommandHandler<CreateInvitationCommand, InvitationLinkDto> handler,
        CancellationToken cancellationToken)
    {
        var command = new CreateInvitationCommand(request.Email ?? string.Empty, request.Role);
        var link = await handler.HandleAsync(command, cancellationToken);
        return Results.Ok(new InvitationLinkResponse(link.Token, link.ExpiresAtUtc));
    }

    private static async Task<IResult> AcceptInvitationAsync(
        AcceptInvitationRequest request,
        ICommandHandler<AcceptInvitationCommand, UserDto> handler,
        CancellationToken cancellationToken)
    {
        var command = new AcceptInvitationCommand(request.Token ?? string.Empty, request.Password ?? string.Empty);
        var user = await handler.HandleAsync(command, cancellationToken);
        return Results.Ok(AuthEndpoints.ToResponse(user));
    }
}
