using FluentAssertions;
using RS.IntegratedResumeEnvironment.Application.Features.Export;
using SkiaSharp;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

/// <summary>
/// Tests of the font fallback used to draw images.
/// </summary>
public sealed class FontRunsTests
{
    /// <summary>
    /// Characters the font lacks are drawn with one that has them.
    /// </summary>
    [Fact]
    public void SplitMissingGlyphUsesAFontThatHasIt()
    {
        using var primary = SKTypeface.FromFamilyName("Consolas");

        List<FontRun> runs = [.. FontRuns.Split("a漢b", primary)];

        runs.Select(static run => run.Text).Should().Equal("a", "漢", "b");
        foreach (FontRun run in runs)
        {
            using SKFont font = new(run.Typeface);
            font.ContainsGlyphs(run.Text).Should().BeTrue("{0} must be drawable", run.Text);
        }
    }
}
