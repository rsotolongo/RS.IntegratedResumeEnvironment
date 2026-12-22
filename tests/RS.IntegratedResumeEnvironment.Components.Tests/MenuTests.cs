using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RS.IntegratedResumeEnvironment.Components.Platform;
using RS.IntegratedResumeEnvironment.Components.State;
using RS.IntegratedResumeEnvironment.Components.Workspace;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of the application menu.
/// </summary>
public sealed class MenuTests
{
    /// <summary>
    /// The workspace menu has no language switch.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task MenuOffersNoLanguageSelectionAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<AppMenu> menu = context.Render<AppMenu>();
            await menu.Find(".menu-toggle").ClickAsync(new()).ConfigureAwait(true);

            menu.Find(".menu").TextContent.Should().NotContain("Language").And.NotContain("Spanish");
        }
    }

    /// <summary>
    /// The theme menu switches to the light theme.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task LightSetsDarkFalseAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            await ChooseAsync(context, "Light theme").ConfigureAwait(true);

            context.Services.GetRequiredService<WorkspaceState>().Dark.Should().BeFalse();
        }
    }

    /// <summary>
    /// Closing the folder empties the workspace.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task CloseFolderClearsWorkspaceAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            WorkspaceState workspace = context.Services.GetRequiredService<WorkspaceState>();
            workspace.Open(new(Fixture.Entry, Fixture.Script));

            await ChooseAsync(context, "Close Folder").ConfigureAwait(true);

            workspace.OpenApplication.Should().BeNull();
            context.Services.GetRequiredService<TerminalState>().Lines.Should().BeEmpty();
        }
    }

    /// <summary>
    /// About describes the application.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task AboutShowsAboutTextAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<AppMenu> menu = await ChooseAsync(context, "About").ConfigureAwait(true);

            IElement dialog = menu.Find("[role=alertdialog]");
            dialog.QuerySelector("header h2")!.TextContent.Should().Be("About");
            dialog.QuerySelector("header button")!.TextContent.Should().Be("OK");
            dialog.TextContent.Should().Contain("Ricardo Sotolongo Integrated Resume Environment (IRE). A Turbo Vision style port of the Ricardo Sotolongo Interactive Resume.");
            dialog.QuerySelector("a")!.TextContent.Should().Be("https://ricardosotolongo.com");
        }
    }

    /// <summary>
    /// Every link opens its page.
    /// </summary>
    /// <param name="name">The link text.</param>
    /// <param name="address">The page.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData("Blog", "https://blog.ricardosotolongo.com")]
    [InlineData("GitHub", "https://github.com/rsotolongo")]
    [InlineData("LinkedIn", "https://linkedin.com/in/rsotolongo")]
    public async Task LinkOpensItsPageAsync(string name, string address)
    {
        ILinkOpener opener = Substitute.For<ILinkOpener>();
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(opener));
        await using (context.ConfigureAwait(true))
        {
            await ChooseAsync(context, name).ConfigureAwait(true);

            await opener.Received(1).OpenAsync(new Uri(address)).ConfigureAwait(true);
        }
    }

    private static async Task<IRenderedComponent<AppMenu>> ChooseAsync(BunitContext context, string item)
    {
        IRenderedComponent<AppMenu> menu = context.Render<AppMenu>();
        await menu.Find(".menu-toggle").ClickAsync(new()).ConfigureAwait(true);
        await menu.FindAll(".menu button").First(button => string.Equals(button.TextContent.Trim(), item, StringComparison.Ordinal)).ClickAsync(new()).ConfigureAwait(true);
        return menu;
    }
}
