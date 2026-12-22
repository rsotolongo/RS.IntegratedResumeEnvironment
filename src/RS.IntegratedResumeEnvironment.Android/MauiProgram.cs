using System.Globalization;
using Microsoft.AspNetCore.Components.WebView.Maui;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RS.IntegratedResumeEnvironment.Components;
using RS.IntegratedResumeEnvironment.Components.Platform;
using RS.IntegratedResumeEnvironment.Infrastructure;
using Serilog;
using Serilog.Events;

namespace RS.IntegratedResumeEnvironment.Android;

internal static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        MauiAppBuilder builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        AddConfiguration(builder);
        AddLogging(builder);
        builder.Services.AddMauiBlazorWebView();
#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
#endif
        builder.Services.AddComponents();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddSingleton<IFileSharer, AndroidFileSharer>();
        builder.Services.AddSingleton<ILinkOpener, AndroidLinkOpener>();
        builder.Services.AddSingleton(new ExportDirectory(AppPaths.Exports));
        return builder.Build();
    }

    private static void AddConfiguration(MauiAppBuilder builder)
    {
        global::Android.Content.Res.AssetManager assets = global::Android.App.Application.Context.Assets
            ?? throw new InvalidOperationException("The app has no assets.");
        using Stream settings = assets.Open("appsettings.json");

        // The JSON provider reads the stream when it is added, so it can be closed afterwards.
        builder.Configuration.AddJsonStream(settings);
        builder.Configuration.AddInMemoryCollection([new KeyValuePair<string, string?>("Data:Directory", AppPaths.Data)]);
    }

    private static void AddLogging(MauiAppBuilder builder)
    {
        Serilog.ILogger logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .WriteTo.File(AppPaths.Logs, formatProvider: CultureInfo.InvariantCulture, rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
            .CreateLogger();
        builder.Logging.AddSerilog(logger, dispose: true);
    }
}
