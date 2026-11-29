using Chatter.Application.TwoFactor;
using Chatter.Application.Users;
using Chatter.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace Chatter.Infrastructure.Identity;

internal static class IdentityRegistration
{
    private const int MinimumPasswordLength = 12;
    private const int MaximumFailedAttempts = 5;
    private const string CookieName = "chatter.session";
    private const string AuthenticationMethodsClaim = "amr";
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);
    private static readonly TimeSpan PasswordResetLifetime = TimeSpan.FromHours(2);
    private static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(12);

    public static void AddIdentityAccounts(this IServiceCollection services, bool requireSecureCookie)
    {
        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = MinimumPasswordLength;
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = MaximumFailedAttempts;
                options.Lockout.DefaultLockoutTimeSpan = LockoutDuration;
            })
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ChatterDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services.Configure<DataProtectionTokenProviderOptions>(options => options.TokenLifespan = PasswordResetLifetime);
        services.AddAuthentication(IdentityConstants.ApplicationScheme).AddIdentityCookies();
        services.ConfigureApplicationCookie(options => ConfigureSessionCookie(options, requireSecureCookie));
        services.Configure<SecurityStampValidatorOptions>(ConfigureStampValidation);
        services.AddHttpContextAccessor();
        services.AddScoped<IUserAccounts, IdentityUserAccounts>();
        services.AddScoped<IUserReader, IdentityUserReader>();
        services.AddScoped<ISessionManager, IdentitySessionManager>();
        services.AddScoped<ITwoFactorAccounts, IdentityTwoFactorAccounts>();
    }

    private static void ConfigureStampValidation(SecurityStampValidatorOptions options)
    {
        options.ValidationInterval = TimeSpan.Zero;
        options.OnRefreshingPrincipal = context =>
        {
            var kept = context.CurrentPrincipal?.Claims.Where(claim => claim.Type == AuthenticationMethodsClaim) ?? [];
            context.NewPrincipal?.Identities.First().AddClaims(kept);
            return Task.CompletedTask;
        };
    }

    private static void ConfigureSessionCookie(CookieAuthenticationOptions options, bool requireSecureCookie)
    {
        options.Cookie.SecurePolicy = requireSecureCookie ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
        options.Cookie.Name = CookieName;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.ExpireTimeSpan = SessionLifetime;
        options.SlidingExpiration = true;
        options.Events.OnRedirectToLogin = context => RejectWith(context, StatusCodes.Status401Unauthorized);
        options.Events.OnRedirectToAccessDenied = context => RejectWith(context, StatusCodes.Status403Forbidden);
    }

    private static Task RejectWith(RedirectContext<CookieAuthenticationOptions> context, int statusCode)
    {
        context.Response.StatusCode = statusCode;
        return Task.CompletedTask;
    }
}
