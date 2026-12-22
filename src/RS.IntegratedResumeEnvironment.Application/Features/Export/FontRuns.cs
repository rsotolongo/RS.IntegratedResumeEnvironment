using System.Globalization;
using System.Text;
using SkiaSharp;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

// Android's monospace font lacks some symbols and draws them as empty boxes.
internal static class FontRuns
{
    public static List<FontRun> Split(string text, SKTypeface primary)
    {
        List<FontRun> runs = [];
        foreach (Rune rune in text.EnumerateRunes())
        {
            SKTypeface typeface = Has(primary, rune) ? primary : SKFontManager.Default.MatchCharacter(rune.Value) ?? primary;
            if (runs.Count > 0 && string.Equals(runs[^1].Typeface.FamilyName, typeface.FamilyName, StringComparison.Ordinal))
            {
                runs[^1] = runs[^1] with { Text = runs[^1].Text + Invariant(rune) };
            }
            else
            {
                runs.Add(new FontRun(Invariant(rune), typeface));
            }
        }

        return runs;
    }

    private static bool Has(SKTypeface typeface, Rune rune)
    {
        using SKFont font = new(typeface);
        return font.ContainsGlyphs(Invariant(rune));
    }

    private static string Invariant(Rune rune)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{rune}");
    }
}
