using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RS.IntegratedResumeEnvironment.Application;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Ui;
using RS.IntegratedResumeEnvironment.Application.Ui.Presenters;
using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using RS.IntegratedResumeEnvironment.Application.Ui.Views;
using RS.IntegratedResumeEnvironment.Infrastructure;
using Serilog;
using Terminal.Gui.App;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
{
    Args = args,
    ContentRootPath = AppContext.BaseDirectory,
});
builder.Logging.ClearProviders();
builder.Services.AddSerilog(configuration => configuration.ReadFrom.Configuration(builder.Configuration));
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddSingleton<BackgroundWork>();

using IHost host = builder.Build();
BorlandSchemes.Register();
using IApplication app = Application.Create();
app.Init();
DosCursor.Install(app);
BackgroundWork work = host.Services.GetRequiredService<BackgroundWork>();
AsyncServiceScope scope = host.Services.CreateAsyncScope();
string? configuredDownloads = builder.Configuration["Downloads:Directory"];
string downloadsDirectory = string.IsNullOrWhiteSpace(configuredDownloads)
    ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads")
    : Path.GetFullPath(configuredDownloads);
WorkspaceController controller = new(app, scope.ServiceProvider.GetRequiredService<ISender>(), work, downloadsDirectory);
controller.Start();
await app.RunAsync(controller.Window, CancellationToken.None).ConfigureAwait(false);
controller.Window.Dispose();
await scope.DisposeAsync().ConfigureAwait(false);
await work.DisposeAsync().ConfigureAwait(false);
await Log.CloseAndFlushAsync().ConfigureAwait(false);
return 0;
