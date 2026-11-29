using Chatter.Application.Audit;
using Chatter.Application.Email;
using Chatter.Application.Health;
using Chatter.Application.Chats;
using Chatter.Application.Invitations;
using Chatter.Application.Flows;
using Chatter.Application.Providers;
using Chatter.Application.Security;
using Chatter.Application.Links;
using Chatter.Infrastructure.Configuration;
using Chatter.Infrastructure.Email;
using Chatter.Infrastructure.Identity;
using Chatter.Domain.Flows;
using Chatter.Infrastructure.Persistence;
using Chatter.Infrastructure.Prompts;
using Chatter.Infrastructure.Providers;
using Chatter.Infrastructure.Security;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Chatter.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "Chatter";
    private const string PublicUrlKey = "App:PublicUrl";
    private const string RequireTwoFactorKey = "Security:RequireTwoFactor";
    private const string KeysPathKey = "DataProtection:KeysPath";
    private const string DefaultKeysPath = "keys";
    private const string DataProtectionApplicationName = "Chatter";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);
        services.AddDbContext<ChatterDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IChatRepository, ChatRepository>();
        services.AddScoped<IChatReader, ChatReader>();
        services.AddScoped<IFlowRepository, FlowRepository>();
        services.AddScoped<IInvitationRepository, InvitationRepository>();
        services.AddSingleton<IInvitationTokens, InvitationTokens>();
        services.AddScoped<IAuditLog, DbAuditLog>();
        services.AddScoped<IAuditLogReader, AuditLogReader>();
        services.AddScoped<IReadinessCheck, DatabaseReadinessCheck>();
        services.AddIdentityAccounts(IsSecureAddress(configuration[PublicUrlKey]));
        services.AddSingleton(new SecurityPolicy(configuration.GetValue<bool>(RequireTwoFactorKey)));
        services.AddSingleton(TimeProvider.System);
        services.AddDataProtectionKeys(configuration);
        services.AddPublicLinks(configuration);
        services.AddProviders(configuration);
        return services;
    }

    public static async Task ApplyMigrationsAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ChatterDbContext>();
        await dbContext.Database.MigrateAsync();
        await IdentityRoleSeeder.SeedAsync(scope.ServiceProvider);
    }

    private static bool IsSecureAddress(string? address)
    {
        return address?.StartsWith("https://", StringComparison.OrdinalIgnoreCase) == true;
    }

    private static void AddDataProtectionKeys(this IServiceCollection services, IConfiguration configuration)
    {
        var keysPath = configuration[KeysPathKey] ?? DefaultKeysPath;
        services.AddDataProtection()
            .SetApplicationName(DataProtectionApplicationName)
            .PersistKeysToFileSystem(new DirectoryInfo(keysPath));
    }

    private static void AddPublicLinks(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(AppOptions.SectionName).Get<AppOptions>() ?? new AppOptions();
        services.AddSingleton(new PublicLinks(options.PublicUrl));
    }

    private static void AddProviders(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(ProviderOptions.SectionName).Get<ProviderOptions>() ?? new ProviderOptions();
        services.AddSingleton(options);

        if (options.UseMocks)
        {
            services.AddSingleton<IEmailSender, MockEmailSender>();
            services.AddScoped<IPromptRunner, MockPromptRunner>();
            services.AddScoped<IConditionEvaluator>(_ => new MockConditionEvaluator(EvaluatorKind.Anthropic));
            services.AddScoped<IConditionEvaluator>(_ => new MockConditionEvaluator(EvaluatorKind.Jev));
            return;
        }

        var anthropic = configuration.GetSection(AnthropicOptions.SectionName).Get<AnthropicOptions>() ?? new AnthropicOptions();
        var jev = configuration.GetSection(JevOptions.SectionName).Get<JevOptions>() ?? new JevOptions();
        var sendGrid = configuration.GetSection(SendGridOptions.SectionName).Get<SendGridOptions>() ?? new SendGridOptions();
        services.AddSingleton(new AnthropicCredentials(anthropic.ApiKey, anthropic.Model));
        services.AddSingleton(new JevCredentials(jev.ApiKey));
        services.AddSingleton(sendGrid);

        var timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        services.AddHttpClient<IEmailSender, SendGridEmailSender>(client =>
        {
            client.BaseAddress = new Uri(sendGrid.BaseUrl);
            client.Timeout = timeout;
        });
        services.AddHttpClient<AnthropicClient>(client =>
        {
            client.BaseAddress = new Uri(options.AnthropicBaseUrl);
            client.Timeout = timeout;
        });
        services.AddHttpClient<JevClient>(client =>
        {
            client.BaseAddress = new Uri(options.JevBaseUrl);
            client.Timeout = timeout;
        });
        services.AddScoped<IPromptRunner, AnthropicPromptRunner>();
        services.AddScoped<IConditionEvaluator, AnthropicConditionEvaluator>();
        services.AddScoped<IConditionEvaluator, JevConditionEvaluator>();
    }
}
