using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RS.IntegratedResumeEnvironment.Components.Screens;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of the DevTools screen.
/// </summary>
public sealed class DevToolsViewTests
{
    /// <summary>
    /// Tapping a skill moves it to the selected list.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task AddSkillMovesItToSelectedAsync()
    {
        BunitContext context = ContextWith(Substitute.For<ISkillSummarizer>());
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<DevToolsView> view = await RenderLoadedAsync(context).ConfigureAwait(true);

            await view.Find(".available button").ClickAsync(new()).ConfigureAwait(true);

            view.Find(".chosen").TextContent.Should().Contain("C#");
            view.Find(".available").TextContent.Should().NotContain("C#");
        }
    }

    /// <summary>
    /// Summarizing needs a skill.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task SummarizeNoSkillsAsksForOneAsync()
    {
        BunitContext context = ContextWith(Substitute.For<ISkillSummarizer>());
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<DevToolsView> view = await RenderLoadedAsync(context).ConfigureAwait(true);

            await view.Find("button.run-tool").ClickAsync(new()).ConfigureAwait(true);

            view.Find(".tool-status").TextContent.Should().Be("Select at least one skill.");
        }
    }

    /// <summary>
    /// Comparing needs a job description.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task CompareEmptyAsksForDescriptionAsync()
    {
        BunitContext context = ContextWith(Substitute.For<ISkillSummarizer>());
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<DevToolsView> view = await RenderLoadedAsync(context).ConfigureAwait(true);
            await view.FindAll("[role=tab]")[1].ClickAsync(new()).ConfigureAwait(true);

            await view.Find("button.run-tool").ClickAsync(new()).ConfigureAwait(true);

            view.Find(".tool-status").TextContent.Should().Be("Enter a job description.");
        }
    }

    /// <summary>
    /// A failing service shows the precomputed example.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task SummarizeServiceFailsShowsExampleAsync()
    {
        ISkillSummarizer summarizer = Substitute.For<ISkillSummarizer>();
        summarizer.SummarizeAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Result<string, Error>.Failure(ToolErrors.ServiceFailed("Summarizer", "down"))));
        BunitContext context = ContextWith(summarizer);
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<DevToolsView> view = await RenderLoadedAsync(context).ConfigureAwait(true);
            await view.Find(".available button").ClickAsync(new()).ConfigureAwait(true);

            await view.Find("button.run-tool").ClickAsync(new()).ConfigureAwait(true);

            await view.WaitForAssertionAsync(() => view.Find(".tool-result").TextContent.Should().Contain("Precomputed example:")).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// Clear empties the selected skills and the summary.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ClearEmptiesSelectionAndSummaryAsync()
    {
        ISkillSummarizer summarizer = Substitute.For<ISkillSummarizer>();
        summarizer.SummarizeAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Result<string, Error>.Success("A short summary.")));
        BunitContext context = ContextWith(summarizer);
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<DevToolsView> view = await RenderLoadedAsync(context).ConfigureAwait(true);
            await view.Find(".available button").ClickAsync(new()).ConfigureAwait(true);
            await view.Find("button.run-tool").ClickAsync(new()).ConfigureAwait(true);
            await view.WaitForAssertionAsync(() => view.Find(".tool-result").TextContent.Should().Contain("A short summary.")).ConfigureAwait(true);

            await view.Find(".tool-actions button:not(.run-tool)").ClickAsync(new()).ConfigureAwait(true);

            view.Find(".tool-result").TextContent.Should().BeEmpty();
            view.Find(".chosen").TextContent.Should().BeEmpty();
        }
    }

    /// <summary>
    /// A second tap while the service is busy sends nothing.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task RunWhileBusySendsOnceAsync()
    {
        TaskCompletionSource<Result<string, Error>> pending = new();
        ISkillSummarizer summarizer = Substitute.For<ISkillSummarizer>();
        summarizer.SummarizeAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).Returns(pending.Task);
        BunitContext context = ContextWith(summarizer);
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<DevToolsView> view = await RenderLoadedAsync(context).ConfigureAwait(true);
            await view.Find(".available button").ClickAsync(new()).ConfigureAwait(true);

            Task first = view.Find("button.run-tool").ClickAsync(new());
            await view.Find("button.run-tool").ClickAsync(new()).ConfigureAwait(true);
            pending.SetResult(Result<string, Error>.Success("Done"));
            await first.ConfigureAwait(true);

            await summarizer.Received(1).SummarizeAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>()).ConfigureAwait(true);
        }
    }

    private static BunitContext ContextWith(ISkillSummarizer summarizer)
    {
        ISkillCatalogSource catalog = Substitute.For<ISkillCatalogSource>();
        catalog.GetAsync(Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Result<SkillCatalog, Error>.Success(new SkillCatalog(["Languages"], [new SkillEntry("C#", "Languages")]))));
        return Fixture.Create(configure: services => services.AddSingleton(catalog).AddSingleton(summarizer).AddSingleton(Substitute.For<IExperienceComparer>()));
    }

    private static async Task<IRenderedComponent<DevToolsView>> RenderLoadedAsync(BunitContext context)
    {
        IRenderedComponent<DevToolsView> view = context.Render<DevToolsView>();
        await view.WaitForElementAsync(".available button").ConfigureAwait(true);
        return view;
    }
}
