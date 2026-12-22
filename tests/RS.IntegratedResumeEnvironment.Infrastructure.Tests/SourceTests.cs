using System.Net;
using FluentAssertions;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Repositories;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Domain.Terminal;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Tests;

/// <summary>
/// Tests of the live-then-local data sources against the shipped data files.
/// </summary>
public sealed class SourceTests
{
    private static readonly string ProfileJson = File.ReadAllText(Path.Combine(SourceFixture.DataDirectory, "profileResponse.en.json"));

    private static readonly string MissingDirectory = Path.Combine(Path.GetTempPath(), "missing-data-dir");

    /// <summary>
    /// A successful live call returns live data.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ProfileLiveSuccessReturnsLiveOriginAsync()
    {
        Result<Sourced<Profile>, Error> result = await SourceFixture.Profile(StubHandler.Json(ProfileJson)).GetAsync(Locale.En, CancellationToken.None).ConfigureAwait(true);

        result.IsSuccess.Should().BeTrue();
        result.Value.Origin.Should().Be(DataOrigin.Live);
        result.Value.Value.FullName.Should().Be("Ricardo Sotolongo");
    }

    /// <summary>
    /// A failing live call falls back to the local file.
    /// </summary>
    /// <param name="status">The HTTP status the live API answers.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.BadGateway)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task ProfileHttpErrorReturnsLocalOriginAsync(HttpStatusCode status)
    {
        Result<Sourced<Profile>, Error> result = await SourceFixture.Profile(StubHandler.Status(status)).GetAsync(Locale.Es, CancellationToken.None).ConfigureAwait(true);

        result.Value.Origin.Should().Be(DataOrigin.Local);
        result.Value.Value.Locale.Should().Be("es");
    }

    /// <summary>
    /// A timeout falls back to the local file.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ProfileTimeoutReturnsLocalOriginAsync()
    {
        var handler = StubHandler.Throwing(new TaskCanceledException("timeout"));

        Result<Sourced<Profile>, Error> result = await SourceFixture.Profile(handler).GetAsync(Locale.En, CancellationToken.None).ConfigureAwait(true);

        result.Value.Origin.Should().Be(DataOrigin.Local);
    }

    /// <summary>
    /// Malformed JSON falls back to the local file.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ProfileMalformedJsonReturnsLocalOriginAsync()
    {
        Result<Sourced<Profile>, Error> result = await SourceFixture.Profile(StubHandler.Json("{ not json")).GetAsync(Locale.En, CancellationToken.None).ConfigureAwait(true);

        result.Value.Origin.Should().Be(DataOrigin.Local);
    }

    /// <summary>
    /// With no live data and no local file the result is a failure naming the file.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ProfileLocalFileMissingReturnsFailureAsync()
    {
        var handler = StubHandler.Status(HttpStatusCode.BadGateway);

        Result<Sourced<Profile>, Error> result = await SourceFixture.Profile(handler, MissingDirectory).GetAsync(Locale.En, CancellationToken.None).ConfigureAwait(true);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Source.Unavailable");
        result.Error.Description.Should().Contain("profileResponse.en.json");
    }

    /// <summary>
    /// Cancelling the caller token propagates instead of falling back.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ProfileCallerCancellationPropagatesAsync()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync().ConfigureAwait(true);
        var handler = StubHandler.Throwing(new TaskCanceledException());

        Func<Task<Result<Sourced<Profile>, Error>>> call = () => SourceFixture.Profile(handler).GetAsync(Locale.En, cancellation.Token);

        await call.Should().ThrowAsync<OperationCanceledException>().ConfigureAwait(true);
    }

    /// <summary>
    /// The local catalog parses every application folder.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task CatalogLocalParsesFolderContentTreeAsync()
    {
        var handler = StubHandler.Status(HttpStatusCode.BadGateway);

        Result<Sourced<IReadOnlyList<ApplicationEntry>>, Error> result = await SourceFixture.Catalog(handler).GetAsync(CancellationToken.None).ConfigureAwait(true);

        result.Value.Origin.Should().Be(DataOrigin.Local);
        result.Value.Value.Should().HaveCount(17);
        result.Value.Value.Single(static entry => entry.Name is "LinkedInProfile").Root.Folders.Should().NotBeEmpty();
    }

    /// <summary>
    /// The local repositories file deserializes.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task RepositoriesLocalReturnsLinksAsync()
    {
        var handler = StubHandler.Status(HttpStatusCode.BadGateway);

        Result<Sourced<IReadOnlyList<RepositoryLink>>, Error> result = await SourceFixture.Repositories(handler).GetAsync(CancellationToken.None).ConfigureAwait(true);

        result.Value.Origin.Should().Be(DataOrigin.Local);
        result.Value.Value.Should().NotBeEmpty();
    }

    /// <summary>
    /// The scripts keep span colors and the result screen flag.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task CommandsParseColoredSpansAndFlagsAsync()
    {
        Result<IReadOnlyList<ApplicationScript>, Error> result = await SourceFixture.Scripts().GetAsync(CancellationToken.None).ConfigureAwait(true);

        result.Value.Should().HaveCount(16);
        result.Value.Single(static script => script.Application is "BusinessCard").Locales.Should().BeEmpty();
        result.Value.Single(static script => script.Application is "ShortBio").Locales.Should().Equal(Locale.En, Locale.Es);
        result.Value.Single(static script => script.Application is "FullBio").Locales.Should().Equal(Locale.En, Locale.Es);
        result.Value.Single(static script => script.Application is "BusinessCard").DownloadFormats.Should().Equal("jpg", "png", "vcf");
        result.Value.Single(static script => script.Application is "ShortBio").DownloadFormats.Should().Equal("pdf", "docx", "json", "md", "xml");
        result.Value.Single(static script => script.Application is "FullBio").DownloadFormats.Should().Equal("pdf", "docx", "json", "md", "xml");
        ApplicationScript devTools = result.Value.Single(static script => script.Application is "DevTools");
        devTools.Commands.Should().Contain(static command => command.IsDefault && command.OpensResultScreen);
        IEnumerable<OutputSpan> spans = result.Value
            .SelectMany(static script => script.Commands)
            .SelectMany(static command => command.Output)
            .SelectMany(static line => line.Spans);
        spans.Any(static span => span.Color is "cyan").Should().BeTrue();
    }
}
