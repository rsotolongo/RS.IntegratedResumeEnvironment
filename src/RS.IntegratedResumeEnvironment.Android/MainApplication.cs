using System.Globalization;
using Android.App;
using Android.Runtime;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RS.IntegratedResumeEnvironment.Infrastructure;
using RS.IntegratedResumeEnvironment.Tui;
using Serilog;
using Serilog.Events;

namespace RS.IntegratedResumeEnvironment.Android;

/// <summary>
/// Holds the services and the running session, which outlive the activity.
/// </summary>
[Application]
internal sealed class MainApplication(nint handle, JniHandleOwnership ownership) : global::Android.App.Application(handle, ownership)
{
    private ServiceProvider? _services;
    private TerminalSession? _session;

    public TerminalSession Session => _session ??= new TerminalSession(_services ??= BuildServices());

    // After the user leaves the program, the next launch starts it again.
    public async Task EndSessionAsync()
    {
        TerminalSession? ended = _session;
        _session = null;
        if (ended is null)
        {
            return;
        }

        await ended.Terminal.DisposeAsync().ConfigureAwait(false);
    }

    private static ServiceProvider BuildServices()
    {
        global::Android.Content.Res.AssetManager assets = Context.Assets ?? throw new InvalidOperationException("The app has no assets.");
        using Stream settings = assets.Open("appsettings.json");

        // The JSON provider reads the stream when it is added, so it can be closed afterwards.
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddJsonStream(settings)
            .AddInMemoryCollection([new KeyValuePair<string, string?>("Data:Directory", AppPaths.Data)])
            .Build();
        Serilog.ILogger logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .MinimumLevel.Override("System", LogEventLevel.Warning)
            .WriteTo.File(AppPaths.Logs, formatProvider: CultureInfo.InvariantCulture, rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
            .CreateLogger();

        ServiceCollection services = new();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddLogging(builder => builder.AddSerilog(logger, dispose: true));
        services.AddTui();
        services.AddInfrastructure(configuration);
        return services.BuildServiceProvider();
    }
}
