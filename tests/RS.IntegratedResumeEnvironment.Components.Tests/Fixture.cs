using Bunit;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RS.IntegratedResumeEnvironment.Components.Platform;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

internal static class Fixture
{
    public static FileNode Code { get; } = new("Program.cs", ["class A", "{", "}"]);

    public static FileNode Image { get; } = new("logo.png", ["abcd"]);

    public static ApplicationScript Script { get; } = new(
        "Demo",
        "Demo app",
        [
            new CommandScript("npm install", "Install packages.", [Line("added 1 package")], OpensResultScreen: false, IsDefault: false),
            new CommandScript("npm run dev", "Start the app.", [Line("ready"), Line("listening")], OpensResultScreen: true, IsDefault: false),
        ]);

    public static ApplicationEntry Entry { get; } = new(
        "Demo",
        new FolderNode("Demo", [new FolderNode("src", [], [new FileNode("main.js", ["let a = 1;"])])], [Code, Image]));

    public static BunitContext Create(DataOrigin origin = DataOrigin.Live, Action<IServiceCollection>? configure = null)
    {
        BunitContext context = new();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.Services.AddLogging();
        context.Services.AddComponents();
        context.Services.AddSingleton(CatalogOf(Result<Sourced<IReadOnlyList<ApplicationEntry>>, Error>.Success(new Sourced<IReadOnlyList<ApplicationEntry>>([Entry], origin))));
        context.Services.AddSingleton(Scripts());
        context.Services.AddSingleton(Substitute.For<IProfileSource>());
        context.Services.AddSingleton(Substitute.For<IRepositorySource>());
        context.Services.AddSingleton(Substitute.For<IFileSharer>());
        context.Services.AddSingleton(Substitute.For<ILinkOpener>());
        context.Services.AddSingleton(new ExportDirectory(Path.Combine(Path.GetTempPath(), "resume-component-tests")));
        configure?.Invoke(context.Services);
        return context;
    }

    public static IApplicationCatalog CatalogOf(Result<Sourced<IReadOnlyList<ApplicationEntry>>, Error> result)
    {
        IApplicationCatalog catalog = Substitute.For<IApplicationCatalog>();
        catalog.GetAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult(result));
        return catalog;
    }

    private static ICommandScriptSource Scripts()
    {
        ICommandScriptSource scripts = Substitute.For<ICommandScriptSource>();
        scripts.GetAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult(Result<IReadOnlyList<ApplicationScript>, Error>.Success([Script])));
        return scripts;
    }

    private static OutputLine Line(string text)
    {
        return new OutputLine([new OutputSpan(text, Color: null, Background: null, Bold: false, Dim: false)]);
    }
}
