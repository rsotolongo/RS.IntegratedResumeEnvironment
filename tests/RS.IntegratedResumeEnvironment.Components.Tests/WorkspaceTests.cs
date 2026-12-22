using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using ProQualEx.TextUtils;
using RS.IntegratedResumeEnvironment.Components.State;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of opening a folder, browsing and reading.
/// </summary>
public sealed class WorkspaceTests
{
    /// <summary>
    /// Local data is announced as offline.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task LoadLocalOriginShowsOfflineStatusAsync()
    {
        BunitContext context = Fixture.Create(DataOrigin.Local);
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();

            await app.WaitForAssertionAsync(() => app.Find(".status").TextContent.Should().Contain("Offline (local data)")).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// With no folder open the status says so, the empty panels stay and the menu is followed by a separator.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task NoFolderShowsStatusEmptyPanelsAndSeparatorAsync()
    {
        BunitContext context = Fixture.Create(DataOrigin.Local);
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();

            await app.WaitForAssertionAsync(() => app.Find(".status").TextContent.Should().EndWith("| (no folder)")).ConfigureAwait(true);
            app.FindAll(".empty-workspace .pane").Should().HaveCount(3);
            app.Find(".open-folder").Should().NotBeNull();
            app.Find("header .separator").TextContent.Should().Be("|");
        }
    }

    /// <summary>
    /// The close boxes of the explorer and terminal close the folder and the one of the editor closes the file.
    /// </summary>
    /// <param name="pane">The pane holding the close box.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData(".files-pane")]
    [InlineData(".terminal-pane")]
    public async Task CloseBoxOfExplorerOrTerminalClosesFolderAsync(string pane)
    {
        BunitContext context = Fixture.Create(DataOrigin.Local);
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();
            await app.WaitForElementAsync(".open-folder button").ConfigureAwait(true);
            await app.Find(".open-folder button").ClickAsync(new()).ConfigureAwait(true);

            await app.Find($"{pane} .close-box").ClickAsync(new()).ConfigureAwait(true);

            app.Find(".open-folder").Should().NotBeNull();
            app.FindAll(".close-box").Should().BeEmpty();
        }
    }

    /// <summary>
    /// A slow load shows that it is loading.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task LoadPendingShowsLoadingAsync()
    {
        TaskCompletionSource<Result<Sourced<IReadOnlyList<ApplicationEntry>>, Error>> pending = new();
        IApplicationCatalog catalog = Substitute.For<IApplicationCatalog>();
        catalog.GetAsync(Arg.Any<CancellationToken>()).Returns(pending.Task);
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(catalog));
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();

            app.Find(".status").TextContent.Should().Contain("Loading...");
        }
    }

    /// <summary>
    /// A failed load is shown in an alert dialog.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task LoadFailureShowsErrorDescriptionAsync()
    {
        IApplicationCatalog catalog = Fixture.CatalogOf(new Error("Test.Broken", "No data at all.", ErrorType.Failure));
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(catalog));
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();

            await app.WaitForAssertionAsync(() => app.Find("[role=alertdialog]").TextContent.Should().Contain("No data at all.")).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// Choosing a file shows it highlighted in the editor tab.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task OpenFileSelectedSwitchesToEditorWithHighlightingAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();
            await app.WaitForElementAsync(".open-folder button").ConfigureAwait(true);
            await ClickAsync(app, ".open-folder button", "Demo app").ConfigureAwait(true);

            await ClickAsync(app, ".tree button", "Program.cs").ConfigureAwait(true);

            await app.WaitForAssertionAsync(() => app.FindAll(".code .span-keyword").Should().NotBeEmpty()).ConfigureAwait(true);
            app.Find(".panel-switcher button[aria-pressed=true]").TextContent.Trim().Should().Be("Editor");
        }
    }

    /// <summary>
    /// A slow image does not replace a file chosen after it.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task OpenFileSlowImageThenTextKeepsTextAsync()
    {
        using ManualResetEventSlim release = new();
        ITextUtils textUtils = Substitute.For<ITextUtils>();
        textUtils.RenderASCII(Arg.Any<string>(), Arg.Any<AsciiRenderOptions>()).Returns(_ =>
        {
            release.Wait(TimeSpan.FromSeconds(10), CancellationToken.None);
            return ["@"];
        });
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(textUtils));
        await using (context.ConfigureAwait(true))
        {
            WorkspaceState state = context.Services.GetRequiredService<WorkspaceState>();

            Task image = state.OpenFileAsync(Fixture.Image, CancellationToken.None);
            await state.OpenFileAsync(Fixture.Code, CancellationToken.None).ConfigureAwait(true);
            release.Set();
            await image.ConfigureAwait(true);

            state.FileName.Should().Be("Program.cs");
        }
    }

    private static Task ClickAsync(IRenderedComponent<ResumeApp> app, string selector, string text)
    {
        IElement button = app.FindAll(selector).First(element => element.TextContent.Contains(text, StringComparison.Ordinal));
        return button.ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
    }
}
