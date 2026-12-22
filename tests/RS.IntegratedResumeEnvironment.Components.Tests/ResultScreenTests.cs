using System.Text.Json;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RS.IntegratedResumeEnvironment.Components.Platform;
using RS.IntegratedResumeEnvironment.Components.Screens;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Repositories;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Domain.Terminal;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of the result screens, downloads and back navigation.
/// </summary>
public sealed class ResultScreenTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = false,
    };

    /// <summary>
    /// Back closes the newest screen first.
    /// </summary>
    [Fact]
    public void TryGoBackOpenScreensClosesNewestFirst()
    {
        BackNavigation navigation = new();
        List<string> closed = [];
        navigation.Push(() => closed.Add("first"));
        navigation.Push(() => closed.Add("second"));

        bool handled = navigation.TryGoBack();

        handled.Should().BeTrue();
        closed.Should().Equal("second");
    }

    /// <summary>
    /// With nothing open, back is left to the system.
    /// </summary>
    [Fact]
    public void TryGoBackNothingOpenReturnsFalse()
    {
        new BackNavigation().TryGoBack().Should().BeFalse();
    }

    /// <summary>
    /// A downloaded file is handed to the share sheet.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task BusinessCardDownloadVcfSharesSavedFileAsync()
    {
        IFileSharer sharer = Substitute.For<IFileSharer>();
        IProfileSource profiles = await ProfilesAsync().ConfigureAwait(true);
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(sharer).AddSingleton(profiles));
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResultScreen> screen = Render(context, "BusinessCard", "vcf");
            await screen.WaitForElementAsync(".downloads .dropdown-toggle").ConfigureAwait(true);

            await screen.ChooseAsync(".downloads", "VCF").ConfigureAwait(true);

            await screen.WaitForAssertionAsync(() => sharer.Received(1).ShareAsync(
                Arg.Is<string>(static path => path.EndsWith(".vcf", StringComparison.Ordinal)),
                Arg.Any<CancellationToken>())).ConfigureAwait(true);
            screen.Find("[role=img]").GetAttribute("aria-label").Should().NotBeNullOrWhiteSpace();
        }
    }

    /// <summary>
    /// Only the formats recorded for the application are offered.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task BioFormatsShowOnlyTheScriptsFormatsAsync()
    {
        IProfileSource profiles = await ProfilesAsync().ConfigureAwait(true);
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(profiles));
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResultScreen> screen = Render(context, "ShortBio", "pdf", "md");

            await screen.WaitForElementAsync(".downloads .dropdown-toggle").ConfigureAwait(true);
            await screen.Find(".downloads .dropdown-toggle").ClickAsync(new()).ConfigureAwait(true);

            screen.FindAll(".downloads .dropdown-list button").Select(static button => button.TextContent).Should().Equal("PDF", "MD");
        }
    }

    /// <summary>
    /// Bio dialogs reload and export the selected language.
    /// </summary>
    /// <param name="application">The bio application.</param>
    /// <param name="name">The export filename fragment.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData("ShortBio", "short-bio-es.json")]
    [InlineData("FullBio", "full-bio-es.json")]
    public async Task BioLanguageChangesContentAndDownloadAsync(string application, string name)
    {
        IProfileSource profiles = await ProfilesAsync().ConfigureAwait(true);
        IFileSharer sharer = Substitute.For<IFileSharer>();
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(profiles).AddSingleton(sharer));
        await using (context.ConfigureAwait(true))
        {
            ApplicationScript script = new(application, application, []) { DownloadFormats = ["json"], Locales = [Locale.En, Locale.Es] };
            IRenderedComponent<ResultScreen> screen = context.Render<ResultScreen>(parameters => parameters.Add(static view => view.Script, script));
            await screen.ChooseAsync(".bio-language", "Spanish").ConfigureAwait(true);

            await screen.WaitForAssertionAsync(() => screen.FindAll(".bio h4").Select(static heading => heading.TextContent).Should().Contain("Experiencia")).ConfigureAwait(true);
            await screen.ChooseAsync(".downloads", "JSON").ConfigureAwait(true);

            await screen.WaitForAssertionAsync(() => sharer.Received(1).ShareAsync(
                Arg.Is<string>(path => path.EndsWith(name, StringComparison.Ordinal)), Arg.Any<CancellationToken>())).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// A download that cannot be written is reported and not shared.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task DownloadWriteFailsShowsErrorAndDoesNotShareAsync()
    {
        IFileSharer sharer = Substitute.For<IFileSharer>();
        IProfileSource profiles = await ProfilesAsync().ConfigureAwait(true);
        string occupied = Path.GetTempFileName();
        try
        {
            BunitContext context = Fixture.Create(configure: services => services.AddSingleton(sharer).AddSingleton(profiles).AddSingleton(new ExportDirectory(occupied)));
            await using (context.ConfigureAwait(true))
            {
                IRenderedComponent<ResultScreen> screen = Render(context, "BusinessCard", "vcf");
                await screen.WaitForElementAsync(".downloads .dropdown-toggle").ConfigureAwait(true);

                await screen.ChooseAsync(".downloads", "VCF").ConfigureAwait(true);

                await screen.WaitForAssertionAsync(() => screen.Find("[role=alertdialog]").TextContent.Should().Contain("could not be written")).ConfigureAwait(true);
                await sharer.DidNotReceive().ShareAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).ConfigureAwait(true);
            }
        }
        finally
        {
            File.Delete(occupied);
        }
    }

    /// <summary>
    /// A repository opens in the browser.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task PortfolioRepositoryIsButtonThatOpensUrlAsync()
    {
        Uri url = new("https://example.test/repo");
        ILinkOpener opener = Substitute.For<ILinkOpener>();
        IRepositorySource repositories = Substitute.For<IRepositorySource>();
        Sourced<IReadOnlyList<RepositoryLink>> links = new([new RepositoryLink("Repo", url, Screenshot: null)], DataOrigin.Live);
        repositories.GetAsync(Arg.Any<CancellationToken>()).Returns(Task.FromResult(Result<Sourced<IReadOnlyList<RepositoryLink>>, Error>.Success(links)));
        BunitContext context = Fixture.Create(configure: services => services.AddSingleton(opener).AddSingleton(repositories));
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResultScreen> screen = Render(context, "PortfolioLanding");
            await screen.WaitForElementAsync(".portfolio button").ConfigureAwait(true);

            await screen.Find(".portfolio button").ClickAsync(new()).ConfigureAwait(true);

            await opener.Received(1).OpenAsync(url).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// An application without a screen says so.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ScreenUnknownApplicationShowsNotAvailableAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResultScreen> screen = Render(context, "Mystery");

            screen.Markup.Should().Contain("This tool is not available yet.");
        }
    }

    /// <summary>
    /// Running the application opens its screen, and back closes it.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task RunResultCommandOpensScreenAndBackClosesItAsync()
    {
        BunitContext context = Fixture.Create();
        await using (context.ConfigureAwait(true))
        {
            IRenderedComponent<ResumeApp> app = context.Render<ResumeApp>();
            await app.WaitForElementAsync(".open-folder button").ConfigureAwait(true);
            await app.Find(".open-folder button").ClickAsync(new()).ConfigureAwait(true);

            await app.Find("button.run").ClickAsync(new()).ConfigureAwait(true);
            await app.WaitForElementAsync(".screen", TimeSpan.FromSeconds(5)).ConfigureAwait(true);
            app.Find("dialog.screen").GetAttribute("aria-labelledby").Should().Be("screen-title");
            context.JSInterop.VerifyInvoke("resume.showModal");
            await app.InvokeAsync(() => context.Services.GetRequiredService<BackNavigation>().TryGoBack()).ConfigureAwait(true);

            await app.WaitForAssertionAsync(() => app.FindAll(".screen").Should().BeEmpty()).ConfigureAwait(true);
        }
    }

    private static IRenderedComponent<ResultScreen> Render(BunitContext context, string application, params string[] formats)
    {
        ApplicationScript script = new(application, application, []) { DownloadFormats = formats };
        return context.Render<ResultScreen>(parameters => parameters.Add(static screen => screen.Script, script));
    }

    private static async Task<IProfileSource> ProfilesAsync()
    {
        string json = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "data", "profileResponse.en.json"), CancellationToken.None).ConfigureAwait(true);
        Sourced<Profile> profile = new(JsonSerializer.Deserialize<Profile>(json, JsonOptions) ?? throw new JsonException("Empty profile."), DataOrigin.Live);
        IProfileSource profiles = Substitute.For<IProfileSource>();
        profiles.GetAsync(Arg.Any<Locale>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult(Result<Sourced<Profile>, Error>.Success(profile)));
        return profiles;
    }
}
