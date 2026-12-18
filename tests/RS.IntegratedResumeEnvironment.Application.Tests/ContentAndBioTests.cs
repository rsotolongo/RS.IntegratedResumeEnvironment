using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Features.Content;
using RS.IntegratedResumeEnvironment.Application.FileTypes;
using RS.IntegratedResumeEnvironment.Application.Indentation;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

/// <summary>
/// Tests of indentation, file types and the bio documents.
/// </summary>
public sealed class ContentAndBioTests
{
    /// <summary>
    /// Braces indent nested blocks.
    /// </summary>
    [Fact]
    public void BraceIndenterIndentsNestedBraces()
    {
        IReadOnlyList<string> result = Indenter.Reindent("A.cs", ["class A", "{", "void M()", "{", "return;", "}", "}"]);

        result.Should().Equal("class A", "{", "    void M()", "    {", "        return;", "    }", "}");
    }

    /// <summary>
    /// Pascal begin and end indent their bodies.
    /// </summary>
    [Fact]
    public void PascalIndenterIndentsBeginEnd()
    {
        IReadOnlyList<string> result = Indenter.Reindent("Main.pas", ["begin", "writeln(1);", "end."]);

        result.Should().Equal("begin", "  writeln(1);", "end.");
    }

    /// <summary>
    /// Tags indent their children.
    /// </summary>
    [Fact]
    public void TagIndenterIndentsChildren()
    {
        IReadOnlyList<string> result = Indenter.Reindent("a.xml", ["<a>", "<b/>", "</a>"]);

        result.Should().Equal("<a>", "  <b/>", "</a>");
    }

    /// <summary>
    /// Unknown extensions and extensionless names stay as received.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    [Theory]
    [InlineData("notes.unknownext")]
    [InlineData("LICENSE")]
    public void UnknownFilesStayUnchangedAndPlain(string fileName)
    {
        IReadOnlyList<string> lines = ["  keep", "as is"];

        Indenter.Reindent(fileName, lines).Should().Equal(lines);
        FileTypeTable.LanguageOf(fileName).Should().Be(FileTypeTable.PlainText);
    }

    /// <summary>
    /// The file text query reindents and names the language.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task GetFileTextReturnsIndentedLinesAndLanguageAsync()
    {
        await using ServiceProvider provider = TestHost.Build();
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        Result<FileText, Error> result = await TestHost.SenderOf(scope).SendAsync(new GetFileTextQuery("A.cs", ["{", "x;", "}"]), CancellationToken.None).ConfigureAwait(true);

        result.Value.Language.Should().Be("csharp");
        result.Value.Lines.Should().Equal("{", "    x;", "}");
    }

    /// <summary>
    /// The short bio keeps two experiences with at most three highlights each.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task GetShortBioTakesTwoExperiencesWithThreeHighlightsAsync()
    {
        Profile profile = await Samples.LoadProfileAsync().ConfigureAwait(true);
        await using ServiceProvider provider = TestHost.Build(services => services.AddSingleton(ProfilesOf(profile)));
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        Result<Sourced<BioDocument>, Error> result = await TestHost.SenderOf(scope).SendAsync(new GetBioQuery(Locale.En, BioKind.Short), CancellationToken.None).ConfigureAwait(true);

        BioSection experience = result.Value.Value.Sections.Single(static section => section.Heading is "Experience");
        experience.Lines.Count(static line => line.StartsWith("  - ", StringComparison.Ordinal)).Should().BeLessThanOrEqualTo(6);
        experience.Lines.Count(static line => line.Contains(" (20", StringComparison.Ordinal)).Should().Be(2);
    }

    /// <summary>
    /// The full bio includes every section the profile has.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task GetFullBioIncludesAllSectionsAsync()
    {
        Profile profile = await Samples.LoadProfileAsync().ConfigureAwait(true);
        await using ServiceProvider provider = TestHost.Build(services => services.AddSingleton(ProfilesOf(profile)));
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        Result<Sourced<BioDocument>, Error> result = await TestHost.SenderOf(scope).SendAsync(new GetBioQuery(Locale.En, BioKind.Full), CancellationToken.None).ConfigureAwait(true);

        result.Value.Value.Sections.Select(static section => section.Heading).Should().Contain(["Contact", "About", "Experience", "Education", "Skills", "Recommendations"]);
    }

    private static IProfileSource ProfilesOf(Profile profile)
    {
        IProfileSource source = Substitute.For<IProfileSource>();
        source.GetAsync(Arg.Any<Locale>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult(Result<Sourced<Profile>, Error>.Success(new Sourced<Profile>(profile, DataOrigin.Local))));
        return source;
    }
}
