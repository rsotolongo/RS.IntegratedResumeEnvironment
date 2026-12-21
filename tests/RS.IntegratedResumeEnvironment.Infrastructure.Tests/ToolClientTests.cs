using System.Net;
using FluentAssertions;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;
using RS.IntegratedResumeEnvironment.Infrastructure.Tools;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Tests;

/// <summary>
/// Tests of the developer tool service clients.
/// </summary>
public sealed class ToolClientTests
{
    private const string _envelopeStart = "<s:Envelope xmlns:s=\"http://schemas.xmlsoap.org/soap/envelope/\" xmlns:c=\"urn:rs:skills-catalog:v1\"><s:Body>";
    private const string _envelopeEnd = "</s:Body></s:Envelope>";

    /// <summary>
    /// The catalog joins the categories and skills of the two SOAP calls.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CatalogGetReturnsCategoriesAndSkillsAsync()
    {
        int calls = 0;
        using var handler = new StubHandler(_ => Reply(++calls));
        using HttpClient http = SourceFixture.Client(handler);

        Result<SkillCatalog, Error> result = await new SkillCatalogClient(http).GetAsync(CancellationToken.None).ConfigureAwait(true);

        result.IsSuccess.Should().BeTrue();
        result.Value.Categories.Should().Equal("Languages");
        result.Value.Skills.Should().Equal(new SkillEntry("C#", "Languages"));
    }

    /// <summary>
    /// A SOAP reply of the wrong shape is a failure.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CatalogGetWithUnexpectedReplyFailsAsync()
    {
        using var handler = StubHandler.Json("<nope/>");
        using HttpClient http = SourceFixture.Client(handler);

        Result<SkillCatalog, Error> result = await new SkillCatalogClient(http).GetAsync(CancellationToken.None).ConfigureAwait(true);

        result.IsSuccess.Should().BeFalse();
        result.Error.Code.Should().Be("Tools.ServiceFailed");
    }

    /// <summary>
    /// The summarizer returns the summary text.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SummarizeReturnsSummaryAsync()
    {
        using var handler = StubHandler.Json("{\"summary\":\"Builds things.\"}");
        using HttpClient http = SourceFixture.Client(handler);

        Result<string, Error> result = await new SkillSummarizerClient(http).SummarizeAsync(["C#"], CancellationToken.None).ConfigureAwait(true);

        result.Value.Should().Be("Builds things.");
    }

    /// <summary>
    /// Failures of the summarizer carry the status and never the body.
    /// </summary>
    /// <param name="status">The HTTP status.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData(HttpStatusCode.TooManyRequests)]
    [InlineData(HttpStatusCode.BadGateway)]
    public async Task SummarizeWithFailureStatusFailsAsync(HttpStatusCode status)
    {
        using var handler = StubHandler.Status(status);
        using HttpClient http = SourceFixture.Client(handler);

        Result<string, Error> result = await new SkillSummarizerClient(http).SummarizeAsync(["C#"], CancellationToken.None).ConfigureAwait(true);

        result.Error.Description.Should().Contain($"HTTP {status:D}");
    }

    /// <summary>
    /// An unreachable comparer is a failure, not an exception.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CompareWhenUnreachableFailsAsync()
    {
        using var handler = StubHandler.Throwing(new HttpRequestException("down"));
        using HttpClient http = SourceFixture.Client(handler);

        Result<ExperienceMatch, Error> result = await new ExperienceComparerClient(http).CompareAsync("job", CancellationToken.None).ConfigureAwait(true);

        result.IsSuccess.Should().BeFalse();
    }

    /// <summary>
    /// A matching experience is read with its highlights.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CompareReturnsMatchAsync()
    {
        using var handler = StubHandler.Json("{\"experience\":{\"companyName\":\"Acme\",\"highlights\":[\"One\"]},\"score\":0.5}");
        using HttpClient http = SourceFixture.Client(handler);

        Result<ExperienceMatch, Error> result = await new ExperienceComparerClient(http).CompareAsync("job", CancellationToken.None).ConfigureAwait(true);

        result.Value.Should().BeEquivalentTo(new ExperienceMatch("Acme", 0.5, ["One"]));
    }

    /// <summary>
    /// A null experience means nothing matched.
    /// </summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CompareWithNullExperienceReturnsNoMatchAsync()
    {
        using var handler = StubHandler.Json("{\"experience\":null,\"score\":0.1}");
        using HttpClient http = SourceFixture.Client(handler);

        Result<ExperienceMatch, Error> result = await new ExperienceComparerClient(http).CompareAsync("job", CancellationToken.None).ConfigureAwait(true);

        result.Value.CompanyName.Should().BeNull();
    }

    private static HttpResponseMessage Reply(int call)
    {
        string payload = call is 1
            ? "<c:GetCategoriesResponse><c:category><c:name>Languages</c:name></c:category></c:GetCategoriesResponse>"
            : "<c:GetSkillsResponse><c:skill><c:name>C#</c:name><c:category>Languages</c:category></c:skill></c:GetSkillsResponse>";
        return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(_envelopeStart + payload + _envelopeEnd) };
    }
}
