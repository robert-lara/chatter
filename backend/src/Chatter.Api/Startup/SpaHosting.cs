using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.FileProviders;

namespace Chatter.Api.Startup;

public static class SpaHosting
{
    private const string WebRootKey = "Spa:WebRoot";
    private const string IndexFile = "index.html";
    private const string NotApiOrFilePattern = "{*path:regex(^(?!api(/|$))[^.]*$)}";
    private const string ImmutableCache = "public, max-age=31536000, immutable";
    private const string RevalidateCache = "no-cache";

    public static WebApplication UseSpaHosting(this WebApplication app)
    {
        var webRoot = app.Configuration[WebRootKey] ?? app.Environment.WebRootPath;

        if (!Directory.Exists(webRoot ?? string.Empty))
        {
            return app;
        }

        var files = new PhysicalFileProvider(webRoot!);
        var options = new StaticFileOptions { FileProvider = files, OnPrepareResponse = SetCacheHeaders };
        app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = files });
        app.UseStaticFiles(options);
        app.MapFallbackToFile(NotApiOrFilePattern, IndexFile, options).AllowAnonymous();
        return app;
    }

    private static void SetCacheHeaders(StaticFileResponseContext context)
    {
        var name = context.File.Name;
        var isHashedAsset = name.EndsWith(".js", StringComparison.Ordinal) || name.EndsWith(".css", StringComparison.Ordinal);

        context.Context.Response.Headers.CacheControl = isHashedAsset ? ImmutableCache : RevalidateCache;
    }
}
