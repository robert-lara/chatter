using System.Net;
using System.Net.Http.Json;
using Chatter.Application.Health;
using Chatter.Tests.Accounts;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Chatter.Tests.Security;

public sealed class WebSecurityTests : IDisposable
{
    private const string Password = "correct horse battery";

    private readonly string _webRoot = Path.Combine(Path.GetTempPath(), "chatter-webroot-" + Guid.NewGuid());
    private readonly List<IDisposable> _disposables = new();

    public WebSecurityTests()
    {
        Directory.CreateDirectory(_webRoot);
        File.WriteAllText(Path.Combine(_webRoot, "index.html"), "<html>the app</html>");
        File.WriteAllText(Path.Combine(_webRoot, "main-ABC123.js"), "console.log('app');");
    }

    public void Dispose()
    {
        foreach (var disposable in _disposables)
        {
            disposable.Dispose();
        }

        Directory.Delete(_webRoot, recursive: true);
    }

    [Fact]
    public async Task Response_AnyRequest_CarriesTheSecurityHeaders()
    {
        var response = await NewFactory().CreateApiClient().GetAsync("/api/health");

        Assert.Contains("default-src 'self'", Header(response, "Content-Security-Policy"));
        Assert.Contains("frame-ancestors 'none'", Header(response, "Content-Security-Policy"));
        Assert.DoesNotContain("unsafe-eval", Header(response, "Content-Security-Policy"));
        Assert.DoesNotContain("script-src 'self' 'unsafe-inline'", Header(response, "Content-Security-Policy"));
        Assert.Equal("nosniff", Header(response, "X-Content-Type-Options"));
        Assert.Equal("DENY", Header(response, "X-Frame-Options"));
        Assert.Equal("no-referrer", Header(response, "Referrer-Policy"));
        Assert.Equal("no-store", Header(response, "Cache-Control"));
    }

    [Fact]
    public async Task Response_ErrorAnswer_StillCarriesTheSecurityHeaders()
    {
        var response = await NewFactory().CreateApiClient().GetAsync("/api/chats");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("nosniff", Header(response, "X-Content-Type-Options"));
    }

    [Fact]
    public async Task Hsts_PlainHttp_IsNotSent()
    {
        var response = await NewFactory().CreateApiClient().GetAsync("/api/health");

        Assert.False(response.Headers.Contains("Strict-Transport-Security"));
    }

    [Fact]
    public async Task Hsts_ProxyForwardsHttpsAndIsTrusted_IsSent()
    {
        var client = NewFactory(trustForwardedHeaders: true).CreateApiClient();
        client.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");

        var response = await client.GetAsync("/api/health");

        Assert.Contains("max-age=31536000", Header(response, "Strict-Transport-Security"));
    }

    [Fact]
    public async Task Hsts_ProxyHeaderButProxyNotTrusted_IsIgnored()
    {
        var client = NewFactory().CreateApiClient();
        client.DefaultRequestHeaders.Add("X-Forwarded-Proto", "https");

        var response = await client.GetAsync("/api/health");

        Assert.False(response.Headers.Contains("Strict-Transport-Security"));
    }

    [Fact]
    public async Task SessionCookie_PublicUrlIsHttps_IsSecureHttpOnlyAndSameSiteStrict()
    {
        var factory = NewFactory(publicUrl: "https://chat.example.com");
        var client = factory.CreateApiClient();
        var token = ChatterApiFactory.InvitationTokenFrom(Assert.Single(factory.Emails.Sent));

        var response = await client.PostAsJsonAsync("/api/invitations/accept", new { token, password = Password });

        var cookie = response.Headers.GetValues("Set-Cookie").Single(value => value.StartsWith("chatter.session"));
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Spa_DeepLink_ServesTheAppWithRevalidationAndSecurityHeaders()
    {
        var client = NewFactory(webRoot: _webRoot).CreateApiClient();

        var response = await client.GetAsync("/chats/123");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("the app", await response.Content.ReadAsStringAsync());
        Assert.Equal("no-cache", Header(response, "Cache-Control"));
        Assert.Contains("default-src 'self'", Header(response, "Content-Security-Policy"));
    }

    [Fact]
    public async Task Spa_Root_ServesTheApp()
    {
        var response = await NewFactory(webRoot: _webRoot).CreateApiClient().GetAsync("/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("the app", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Spa_HashedScript_IsCachedForAYear()
    {
        var response = await NewFactory(webRoot: _webRoot).CreateApiClient().GetAsync("/main-ABC123.js");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("immutable", Header(response, "Cache-Control"));
    }

    [Fact]
    public async Task Spa_MissingFile_IsNotFoundInsteadOfTheApp()
    {
        var response = await NewFactory(webRoot: _webRoot).CreateApiClient().GetAsync("/missing-file.js");

        Assert.NotEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain("the app", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Spa_UnknownApiPath_IsNotFoundInsteadOfTheApp()
    {
        var response = await NewFactory(webRoot: _webRoot).CreateApiClient().GetAsync("/api/does-not-exist");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.DoesNotContain("the app", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Health_Live_AlwaysAnswersAndReadyAnswersWhenTheDatabaseIsReachable()
    {
        var client = NewFactory().CreateApiClient();

        var live = await client.GetAsync("/api/health/live");
        var ready = await client.GetAsync("/api/health/ready");

        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ready.StatusCode);
        Assert.Contains("Ready", await ready.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Health_Ready_DatabaseDown_Answers503ButLiveStaysUp()
    {
        var factory = NewFactory().WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddScoped<IReadinessCheck, DownReadinessCheck>()));
        _disposables.Add(factory);
        var client = factory.CreateClient();

        var ready = await client.GetAsync("/api/health/ready");
        var live = await client.GetAsync("/api/health/live");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, ready.StatusCode);
        Assert.Equal(HttpStatusCode.OK, live.StatusCode);
    }

    private ChatterApiFactory NewFactory(bool trustForwardedHeaders = false, string? webRoot = null, string publicUrl = ChatterApiFactory.PublicUrl)
    {
        var factory = new ChatterApiFactory(trustForwardedHeaders: trustForwardedHeaders, webRoot: webRoot, publicUrl: publicUrl);
        _disposables.Add(factory);
        return factory;
    }

    private static string Header(HttpResponseMessage response, string name)
    {
        return response.Headers.TryGetValues(name, out var values) ? string.Join(",", values) : string.Empty;
    }

    private sealed class DownReadinessCheck : IReadinessCheck
    {
        public Task<bool> IsReadyAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(false);
        }
    }
}
