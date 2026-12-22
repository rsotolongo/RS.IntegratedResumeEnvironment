using FluentAssertions;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Domain.Terminal;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

/// <summary>
/// Tests of the pure screen builders.
/// </summary>
public sealed class UiScreenTests
{
    /// <summary>
    /// Wrapping never produces a line longer than the width.
    /// </summary>
    /// <param name="width">The wrap width.</param>
    [Theory]
    [InlineData(20)]
    [InlineData(40)]
    [InlineData(90)]
    public void WrapKeepsLinesWithinWidth(int width)
    {
        List<string> lines = TextWrap.Wrap("alpha beta gamma delta epsilon zeta eta theta iota kappa lambda mu nu xi omicron pi rho sigma", width);

        lines.Should().OnlyContain(line => line.Length <= width);
        string.Join(' ', lines).Should().Contain("omicron");
    }

    /// <summary>
    /// Empty text still yields one empty line.
    /// </summary>
    [Fact]
    public void WrapEmptyTextReturnsOneEmptyLine()
    {
        TextWrap.Wrap(string.Empty, 40).Should().Equal(string.Empty);
    }

    /// <summary>
    /// The business card shows each contact value and a dash for missing ones.
    /// </summary>
    [Fact]
    public void BusinessCardShowsContactsAndDashesForMissing()
    {
        BusinessCard card = new("Ada Lovelace", "Mathematician", Phone: null, "ada@example.test", Website: null);

        string text = string.Join('\n', BusinessCardScreen.Render(card).Select(static line => string.Concat(line.Spans.Select(static span => span.Text))));

        text.Should().Contain("Ada Lovelace").And.Contain("ada@example.test").And.Contain("Phone     ⇒ \"-\"");
    }

    /// <summary>
    /// Bio headers are yellow and section headings are followed by a blank line.
    /// </summary>
    [Fact]
    public void BioUsesYellowHeadersAndSpacedSectionHeadings()
    {
        BioDocument document = new("Ada Lovelace", "Mathematician", [new BioSection("Summary", ["Computing"])]);

        List<StyledLine> lines = BioScreen.Render(document, 80);

        lines.SelectMany(static line => line.Spans).Should().Equal(
            new StyledSpan("Ada Lovelace", SpanStyle.Yellow),
            new StyledSpan("Mathematician", SpanStyle.Yellow),
            new StyledSpan(string.Empty, SpanStyle.Normal),
            new StyledSpan("▌ SUMMARY", SpanStyle.Cyan),
            new StyledSpan(string.Empty, SpanStyle.Normal),
            new StyledSpan("Computing", SpanStyle.Normal));
    }

    /// <summary>
    /// The highlighter marks comments, strings, numbers and keywords in C#.
    /// </summary>
    [Fact]
    public void HighlighterClassifiesCSharpTokens()
    {
        StyledLine line = SyntaxHighlighter.Highlight("return \"x\"; // done 42", "csharp");

        line.Spans.Select(static span => span.Style).Should().Contain([SpanStyle.Keyword, SpanStyle.StringLiteral, SpanStyle.Comment]);
    }

    /// <summary>
    /// Plain text is not highlighted.
    /// </summary>
    [Fact]
    public void HighlighterLeavesPlainTextAlone()
    {
        SyntaxHighlighter.Highlight("if (x) return", "text").Spans.Should().ContainSingle();
    }

    /// <summary>
    /// Terminal output backgrounds are mapped to UI-neutral styles.
    /// </summary>
    /// <param name="background">The recorded background name.</param>
    /// <param name="expected">The neutral style.</param>
    [Theory]
    [InlineData("cyan", "Cyan")]
    [InlineData("green", "Green")]
    [InlineData("blue", "Blue")]
    [InlineData("pink", null)]
    public void MapBackgroundReturnsNeutralStyle(string background, string? expected)
    {
        OutputLine line = new([new OutputSpan("x", Color: null, background, Bold: false, Dim: false)]);

        OutputLineMapper.Map(line).Spans[0].Background?.ToString().Should().Be(expected);
    }
}
