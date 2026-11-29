using Chatter.Domain.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Chatter.Infrastructure.Identity;

internal static class IdentityRoleSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

        foreach (var role in Enum.GetValues<UserRole>())
        {
            if (!await roleManager.RoleExistsAsync(role.ToString()))
            {
                (await roleManager.CreateAsync(new IdentityRole<Guid>(role.ToString()))).ThrowIfFailed("Role");
            }
        }
    }
}
