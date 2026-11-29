using Chatter.Api.Endpoints;
using Chatter.Api.Configuration;
using Chatter.Api.ErrorHandling;
using Chatter.Api.Observability;
using Chatter.Api.Security;
using Chatter.Api.Startup;
using Chatter.Application;
using Chatter.Application.Security;
using Chatter.Domain.Users;
using Chatter.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using System.Text.Json.Serialization;

const string FrontendCorsPolicy = "Frontend";
const string AllowedOriginsKey = "Cors:AllowedOrigins";
const string RequireTwoFactorKey = "Security:RequireTwoFactor";
const string TrustForwardedHeadersKey = "Security:TrustForwardedHeaders";

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.EnsureRequiredSettings();

var requireTwoFactor = builder.Configuration.GetValue<bool>(RequireTwoFactorKey);
var trustForwardedHeaders = builder.Configuration.GetValue<bool>(TrustForwardedHeadersKey);
var allowedOrigins = builder.Configuration.GetSection(AllowedOriginsKey).Get<string[]>() ?? [];

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ValidationFailedExceptionHandler>();
builder.Services.AddExceptionHandler<ChatNotFoundExceptionHandler>();
builder.Services.AddExceptionHandler<InvalidFlowExceptionHandler>();
builder.Services.AddExceptionHandler<BadRequestExceptionHandler>();
builder.Services.AddExceptionHandler<ProviderExceptionHandler>();
builder.Services.AddExceptionHandler<AccountExceptionHandler>();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddCors(options =>
    options.AddPolicy(FrontendCorsPolicy, policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireAssertion(context => TwoFactorRule.IsSatisfied(context.User, requireTwoFactor))
        .Build();
    options.AddPolicy(AuthorizationPolicies.Admin, policy => policy
        .RequireRole(nameof(UserRole.Admin))
        .RequireAssertion(context => TwoFactorRule.IsSatisfied(context.User, requireTwoFactor)));
    options.AddPolicy(AuthorizationPolicies.SignedIn, policy => policy.RequireAuthenticatedUser());
});
builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
builder.Services.AddApiRateLimiting();
builder.Services.AddTrustedProxyHeaders();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

await app.Services.ApplyMigrationsAsync();
await app.InviteFirstAdminAsync();

if (trustForwardedHeaders)
{
    app.UseForwardedHeaders();
}

app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<RequestLogMiddleware>();
app.UseExceptionHandler();
app.UseSpaHosting();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
}

app.UseCors(FrontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();
app.UseMiddleware<RequiredRequestHeaderMiddleware>();
app.MapHealthEndpoints();
app.MapAuthEndpoints();
app.MapInvitationEndpoints();
app.MapUserEndpoints();
app.MapAuditEndpoints();
app.MapTwoFactorEndpoints();
app.MapChatEndpoints();
app.MapFlowEndpoints();

app.Run();
