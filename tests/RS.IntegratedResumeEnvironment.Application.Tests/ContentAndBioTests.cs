using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Features.Content;
using RS.IntegratedResumeEnvironment.Application.Features.Export;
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
        result.Value.Value.Sections.Take(2).Select(static section => section.Heading).Should().Equal("Summary", "Skills");
        experience.Lines.Count(static line => line.StartsWith("  - ", StringComparison.Ordinal)).Should().BeLessThanOrEqualTo(6);
        experience.Lines.Count(static line => line.Contains(" (20", StringComparison.Ordinal)).Should().Be(2);
        experience.Lines.Should().Contain(static line => line.Contains("Marcum (2020/03 - 2021/04)", StringComparison.Ordinal));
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

        result.Value.Value.Sections.Select(static section => section.Heading).Should().Contain(["Personal Information", "About", "Experience", "Education", "Skills", "Recommendations"]);
        BioSection experience = result.Value.Value.Sections.Single(static section => section.Heading is "Experience");
        experience.Lines.Should().Contain(static line => line.Contains("Marcum (2020/03 - 2021/04)", StringComparison.Ordinal));
        experience.Lines.Count(static line => line.StartsWith("  Tools and technologies used: ", StringComparison.Ordinal))
            .Should().Be(profile.Experiences.Count(static item => item.Technologies.Count > 0));
        foreach (string heading in new[] { "Education", "Certifications", "Publications", "Honors & Awards", "Organizations", "Interests", "Recommendations" })
        {
            IReadOnlyList<string> lines = result.Value.Value.Sections.Single(section => section.Heading == heading).Lines;
            lines.Count(static line => line.Length is 0).Should().Be(lines.Count / 2);
        }
    }

    /// <summary>
    /// The full bio lists the personal information fields first and the courses right after the publications.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task GetFullBioListsPersonalInformationAndPlacesCoursesAfterPublicationsAsync()
    {
        Profile profile = await Samples.LoadProfileAsync().ConfigureAwait(true);
        await using ServiceProvider provider = TestHost.Build(services => services.AddSingleton(ProfilesOf(profile)));
        await using AsyncServiceScope scope = provider.CreateAsyncScope();

        Result<Sourced<BioDocument>, Error> result = await TestHost.SenderOf(scope).SendAsync(new GetBioQuery(Locale.En, BioKind.Full), CancellationToken.None).ConfigureAwait(true);

        List<string> headings = [.. result.Value.Value.Sections.Select(static section => section.Heading)];
        headings[0].Should().Be("Personal Information");
        headings.IndexOf("Courses").Should().Be(headings.IndexOf("Publications") + 1);
        result.Value.Value.Sections[0].Lines.Select(static line => line[..line.IndexOf(':', StringComparison.Ordinal)])
            .Should().Equal("Location", "Work authorization", "Email", "Phone", "LinkedIn", "GitHub");
    }

    /// <summary>
    /// Bio downloads use the selected directory and the web filename convention.
    /// </summary>
    /// <param name="kind">The bio variant.</param>
    /// <param name="locale">The selected language.</param>
    /// <param name="format">The requested format.</param>
    /// <param name="fileSuffix">The expected filename suffix.</param>
    /// <param name="signature">The start of the resulting file.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData(nameof(BioKind.Short), Locale.En, nameof(ExportFormat.Pdf), "short-bio-en.pdf", "%PDF")]
    [InlineData(nameof(BioKind.Full), Locale.Es, nameof(ExportFormat.Docx), "full-bio-es.docx", "PK")]
    [InlineData(nameof(BioKind.Short), Locale.Es, nameof(ExportFormat.Json), "short-bio-es.json", "{")]
    [InlineData(nameof(BioKind.Full), Locale.En, nameof(ExportFormat.Markdown), "full-bio-en.md", "# ")]
    [InlineData(nameof(BioKind.Full), Locale.En, nameof(ExportFormat.Xml), "full-bio-en.xml", "<?xml")]
    public async Task BioDownloadWritesRequestedFormatAsync(string kind, Locale locale, string format, string fileSuffix, string signature)
    {
        Profile profile = await Samples.LoadProfileAsync().ConfigureAwait(true);
        DirectoryInfo temporary = Directory.CreateTempSubdirectory();
        try
        {
            string downloads = Path.Combine(temporary.FullName, "downloads");
            ExportBioCommandHandler handler = new(ProfilesOf(profile));
            ExportBioCommand command = new(locale, Enum.Parse<BioKind>(kind), Enum.Parse<ExportFormat>(format), downloads);
            Result<string, Error> result = await handler.HandleAsync(command, CancellationToken.None).ConfigureAwait(true);

            result.IsSuccess.Should().BeTrue();
            result.Value.Should().Be(Path.Combine(downloads, "Ricardo-Sotolongo-" + fileSuffix));
            byte[] file = await File.ReadAllBytesAsync(result.Value, CancellationToken.None).ConfigureAwait(true);
            System.Text.Encoding.ASCII.GetString(file, 0, signature.Length).Should().Be(signature);
        }
        finally
        {
            temporary.Delete(recursive: true);
        }
    }

    /// <summary>
    /// Business card downloads use the requested image or contact encoding.
    /// </summary>
    /// <param name="format">The requested format.</param>
    /// <param name="signature">The hexadecimal file signature.</param>
    [Theory]
    [InlineData("jpg", "FFD8FF")]
    [InlineData("png", "89504E470D0A1A0A")]
    [InlineData("vcf", "424547494E3A5643415244")]
    public void BusinessCardDownloadEncodesRequestedFormat(string format, string signature)
    {
        BusinessCard card = new("Ada Lovelace", "Mathematician", "+44 20 0000 0000", "ada@example.test", "https://example.test/");

        byte[] bytes = BusinessCardWriter.Write(card, format);

        Convert.ToHexString(bytes.AsSpan(0, signature.Length / 2)).Should().Be(signature);
    }

    private static IProfileSource ProfilesOf(Profile profile)
    {
        IProfileSource source = Substitute.For<IProfileSource>();
        source.GetAsync(Arg.Any<Locale>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult(Result<Sourced<Profile>, Error>.Success(new Sourced<Profile>(profile, DataOrigin.Local))));
        return source;
    }
}
