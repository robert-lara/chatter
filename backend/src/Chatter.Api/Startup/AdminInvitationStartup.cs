using Chatter.Application.Abstractions;
using Chatter.Application.Email;
using Chatter.Application.Invitations;

namespace Chatter.Api.Startup;

public static class AdminInvitationStartup
{
    private const string AdminEmailKey = "App:AdminEmail";

    public static async Task InviteFirstAdminAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<InviteFirstAdminCommand, Unit>>();
        var command = new InviteFirstAdminCommand(app.Configuration[AdminEmailKey]!);

        try
        {
            await handler.HandleAsync(command, app.Lifetime.ApplicationStopping);
        }
        catch (EmailSendFailedException exception)
        {
            app.Logger.LogError(exception, "The invitation for the first administrator could not be emailed. Fix the email settings and restart.");
        }
    }
}
