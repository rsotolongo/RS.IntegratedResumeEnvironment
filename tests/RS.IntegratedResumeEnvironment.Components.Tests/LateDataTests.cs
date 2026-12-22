using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RS.IntegratedResumeEnvironment.Components.State;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of data that arrives after the first render, as it does on a device.
/// </summary>
public sealed class LateDataTests
{
    /// <summary>
    /// The folder list fills when the catalog arrives.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task LoadCompletesLaterListsApplicationsAsync()
    {
        TaskCompletionSource<Result<Sourced<IReadOnlyList<ApplicationEntry>>, Error>> pending = new();
        IApplicationCatalog catalog = Substitute.For<IApplicationCatalog>();
        catalog.GetAsync(Arg.Any<CancellationToken>()).Returns(pending.Task);
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(catalog));
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();

            pending.SetResult(new Sourced<IReadOnlyList<ApplicationEntry>>([Fixture.Entry], DataOrigin.Live));

            await app.WaitForAssertionAsync(() => app.Find(".open-folder button").TextContent.Should().Be("Demo app")).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// A file that finishes loading while the editor is shown replaces what it shows.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task OpenFileWhileEditorShownShowsTheNewFileAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();
            WorkspaceState workspace = context.Services.GetRequiredService<WorkspaceState>();
            await app.InvokeAsync(() => workspace.Open(new(Fixture.Entry, Fixture.Script))).ConfigureAwait(true);
            await app.InvokeAsync(() => workspace.Select(WorkspaceTab.Editor)).ConfigureAwait(true);

            await app.InvokeAsync(() => workspace.OpenFileAsync(Fixture.Code, CancellationToken.None)).ConfigureAwait(true);

            await app.WaitForAssertionAsync(() => app.Find(".code").TextContent.Should().Contain("class A")).ConfigureAwait(true);
        }
    }
}
