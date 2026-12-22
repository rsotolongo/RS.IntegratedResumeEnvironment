using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using RS.IntegratedResumeEnvironment.Components.Platform;
using RS.IntegratedResumeEnvironment.Components.Screens;
using RS.IntegratedResumeEnvironment.Components.State;
using RS.IntegratedResumeEnvironment.Components.Workspace;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Domain.Terminal;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of the findings of the final review.
/// </summary>
public sealed class ReviewFixTests
{
    /// <summary>
    /// A menu opened while loading gets the applications when they arrive.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task MenuOpenWhileLoadingListsApplicationsAsync()
    {
        TaskCompletionSource<Result<Sourced<IReadOnlyList<ApplicationEntry>>, Error>> pending = new();
        IApplicationCatalog catalog = Substitute.For<IApplicationCatalog>();
        catalog.GetAsync(Arg.Any<CancellationToken>()).Returns(pending.Task);
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(catalog));
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();
            await app.Find(".menu-toggle").ClickAsync(new()).ConfigureAwait(true);

            pending.SetResult(new Sourced<IReadOnlyList<ApplicationEntry>>([Fixture.Entry], DataOrigin.Live));

            await app.WaitForAssertionAsync(() => app.Find(".menu").TextContent.Should().Contain("Demo app")).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// A result screen closes the menu, which would otherwise cover it.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ResultRequestedClosesMenuAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<AppMenu> menu = context.Render<AppMenu>();
            await menu.Find(".menu-toggle").ClickAsync(new()).ConfigureAwait(true);
            TerminalState terminal = context.Services.GetRequiredService<TerminalState>();

            await menu.InvokeAsync(() => terminal.RunAsync(Fixture.Script, CancellationToken.None)).ConfigureAwait(true);

            await menu.WaitForAssertionAsync(() => menu.FindAll(".menu").Should().BeEmpty()).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// The terminal scrolls to the newest output.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task TerminalNewOutputScrollsToEndAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            context.Services.GetRequiredService<WorkspaceState>().Open(new(Fixture.Entry, Fixture.Script));
            IRenderedComponent<TerminalView> view = context.Render<TerminalView>();
            int before = context.JSInterop.Invocations["resume.scrollToEnd"].Count;
            TerminalState terminal = context.Services.GetRequiredService<TerminalState>();

            await view.InvokeAsync(() => terminal.SubmitAsync(Fixture.Script, "help", CancellationToken.None)).ConfigureAwait(true);

            await view.WaitForAssertionAsync(() => context.JSInterop.Invocations["resume.scrollToEnd"].Count.Should().BeGreaterThan(before)).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// An opened folder stays open after switching tabs.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task TreeSwitchingTabsKeepsFoldersOpenAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();
            WorkspaceState workspace = context.Services.GetRequiredService<WorkspaceState>();
            await app.InvokeAsync(() => workspace.Open(new(Fixture.Entry, Fixture.Script))).ConfigureAwait(true);
            await app.Find(".tree button[aria-expanded]").ClickAsync(new()).ConfigureAwait(true);

            await app.InvokeAsync(() => workspace.Select(WorkspaceTab.Editor)).ConfigureAwait(true);
            await app.InvokeAsync(() => workspace.Select(WorkspaceTab.Files)).ConfigureAwait(true);

            app.Find(".tree").TextContent.Should().Contain("main.js");
        }
    }

    /// <summary>
    /// A share that fails is reported and the downloads stay usable.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task DownloadShareFailsShowsErrorAndStaysEnabledAsync()
    {
        IFileSharer sharer = Substitute.For<IFileSharer>();
        sharer.ShareAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).ThrowsAsync(new InvalidOperationException("no share sheet"));
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(sharer));
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<Downloads> downloads = context.Render<Downloads>(static parameters => parameters
                .Add(static d => d.Formats, ["pdf"])
                .Add(static d => d.Save, static _ => Task.FromResult<(string?, string?)>(("file.pdf", null))));

            await downloads.ChooseAsync(".downloads", "PDF").ConfigureAwait(true);

            await downloads.WaitForAssertionAsync(() => downloads.Find("[role=alertdialog]").TextContent.Should().Contain("could not be shared")).ConfigureAwait(true);
            downloads.Find(".downloads .dropdown-toggle").HasAttribute("disabled").Should().BeFalse();
        }
    }

    /// <summary>
    /// Focus moves into a result screen so that a screen reader announces it.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ResultScreenOpenedTakesFocusAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResultScreen> screen = context.Render<ResultScreen>(static parameters => parameters.Add(static s => s.Script, new ApplicationScript("Mystery", "Mystery", [])));

            context.JSInterop.VerifyInvoke("resume.showModal");
            screen.Find("dialog button[autofocus]").TextContent.Should().Be("Close");
        }
    }
}
