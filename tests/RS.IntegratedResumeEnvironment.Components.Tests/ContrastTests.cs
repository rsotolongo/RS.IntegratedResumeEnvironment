using System.Globalization;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of the colour contrast of both themes.
/// </summary>
public sealed partial class ContrastTests
{
    private static readonly string Css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "app.css"));

    [GeneratedRegex("--(?<name>[a-z-]+): #(?<value>[0-9a-f]{6});", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Variable { get; }

    /// <summary>
    /// Each text colour reaches 4.5 to 1 on its background.
    /// </summary>
    /// <param name="theme">The theme class.</param>
    [Theory]
    [InlineData("theme-dark")]
    [InlineData("theme-light")]
    public void ThemeTextColoursMeetContrast(string theme)
    {
        Dictionary<string, string> colours = Colours(theme);
        var texts = colours.Keys.Where(static key => key.StartsWith("fg-", StringComparison.Ordinal)).ToList();

        texts.Should().HaveCountGreaterThan(10);
        foreach (string text in texts)
        {
            string background = colours.GetValueOrDefault("bg-" + text[3..], colours["bg-main"]);
            Ratio(colours[text], background).Should().BeGreaterThanOrEqualTo(4.5, "{0} must be readable", text);
        }
    }

    /// <summary>
    /// The focus outline reaches 3 to 1 on what surrounds it.
    /// </summary>
    /// <param name="theme">The theme class.</param>
    [Theory]
    [InlineData("theme-dark")]
    [InlineData("theme-light")]
    public void ThemeFocusOutlineMeetsContrast(string theme)
    {
        Dictionary<string, string> colours = Colours(theme);

        Ratio(colours["focus"], colours["bg-main"]).Should().BeGreaterThanOrEqualTo(3);
        Ratio(colours["focus-control"], colours["bg-button"]).Should().BeGreaterThanOrEqualTo(3);
        Ratio(colours["focus-control"], colours["bg-bar"]).Should().BeGreaterThanOrEqualTo(3);
    }

    private static Dictionary<string, string> Colours(string theme)
    {
        int start = Css.IndexOf("." + theme + " {", StringComparison.Ordinal);
        string block = Css[start..Css.IndexOf('}', start)];
        return Variable.Matches(block).ToDictionary(static match => match.Groups["name"].Value, static match => match.Groups["value"].Value, StringComparer.Ordinal);
    }

    private static double Ratio(string first, string second)
    {
        double a = Luminance(first);
        double b = Luminance(second);
        return (Math.Max(a, b) + 0.05) / (Math.Min(a, b) + 0.05);
    }

    private static double Luminance(string colour)
    {
        return (0.2126 * Channel(colour[..2])) + (0.7152 * Channel(colour[2..4])) + (0.0722 * Channel(colour[4..]));
    }

    private static double Channel(string hex)
    {
        double value = int.Parse(hex, NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
        return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    }
}
