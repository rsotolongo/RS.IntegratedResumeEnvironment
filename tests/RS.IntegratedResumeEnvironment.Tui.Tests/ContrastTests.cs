using FluentAssertions;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Tui.Dialogs;
using RS.IntegratedResumeEnvironment.Tui.Styling;
using Terminal.Gui.App;
using Terminal.Gui.Configuration;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Tui.Tests;

/// <summary>
/// Tests of the text contrast of both themes (WCAG 2.2, 1.4.3 and 1.4.11).
/// </summary>
[Collection("Terminal")]
public sealed class ContrastTests
{
    private const double _text = 4.5;
    private const double _symbol = 3;

    /// <summary>
    /// Every text role of a scheme is readable. The dialog frame draws its text in another colour, tested on screen.
    /// </summary>
    /// <param name="name">The scheme name.</param>
    [Theory]
    [InlineData(BorlandSchemes.Desktop)]
    [InlineData(BorlandSchemes.Chrome)]
    [InlineData(BorlandSchemes.Console)]
    [InlineData(BorlandSchemes.LightDesktop)]
    [InlineData(BorlandSchemes.LightChrome)]
    [InlineData(BorlandSchemes.Frame)]
    [InlineData(BorlandSchemes.LightFrame)]
    [InlineData(BorlandSchemes.Input)]
    [InlineData(BorlandSchemes.List)]
    [InlineData(BorlandSchemes.Button)]
    public void SchemeTextMeetsContrast(string name)
    {
        BorlandSchemes.Register();
        Scheme scheme = SchemeManager.GetScheme(name);
        Dictionary<string, Terminal.Gui.Drawing.Attribute> roles = new(StringComparer.Ordinal)
        {
            ["Normal"] = scheme.Normal,
            ["HotNormal"] = scheme.HotNormal,
            ["Focus"] = scheme.Focus,
            ["HotFocus"] = scheme.HotFocus,
            ["Active"] = scheme.Active,
            ["HotActive"] = scheme.HotActive,
            ["Highlight"] = scheme.Highlight,
            ["Editable"] = scheme.Editable,
            ["ReadOnly"] = scheme.ReadOnly,
            ["CodeComment"] = scheme.CodeComment,
            ["CodeKeyword"] = scheme.CodeKeyword,
        };

        foreach ((string role, Terminal.Gui.Drawing.Attribute attribute) in roles)
        {
            Contrast.Ratio(attribute.Foreground, attribute.Background).Should().BeGreaterThanOrEqualTo(_text, "{0} of {1}", role, name);
        }
    }

    /// <summary>
    /// Every syntax and output colour is readable on the content of both themes, with and without its own background.
    /// </summary>
    /// <param name="name">The content scheme name.</param>
    [Theory]
    [InlineData(BorlandSchemes.Desktop)]
    [InlineData(BorlandSchemes.Console)]
    [InlineData(BorlandSchemes.LightDesktop)]
    public void SpanTextMeetsContrast(string name)
    {
        BorlandSchemes.Register();
        using View view = new() { SchemeName = name };
        SpanStyle?[] backgrounds = [null, SpanStyle.Cyan, SpanStyle.Green, SpanStyle.Blue];

        foreach (SpanStyle style in Enum.GetValues<SpanStyle>())
        {
            foreach (SpanStyle? background in backgrounds)
            {
                Terminal.Gui.Drawing.Attribute resolved = SpanPalette.Resolve(view, new StyledSpan("x", style, background));

                Contrast.Ratio(resolved.Foreground, resolved.Background).Should().BeGreaterThanOrEqualTo(_text, "{0} on {1} of {2}", style, background, name);
            }
        }
    }

    /// <summary>
    /// A dialog's title and brackets are readable on grey, and so is its close box.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task DialogTitleAndCloseBoxMeetContrastAsync()
    {
        Cell[][] cells = await VirtualScreen.CaptureAsync(static app => DialogFactory.ShowMessage(app, "Title", "Body"), dark: true).ConfigureAwait(true);

        VirtualScreen.Check(cells, "Title", _text);
        VirtualScreen.Check(cells, "[", _text);
        VirtualScreen.Check(cells, "■", _symbol);
    }

    /// <summary>
    /// The close boxes of the panels are visible in both themes.
    /// </summary>
    /// <param name="dark">Whether the theme is dark.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PanelCloseBoxMeetsContrastAsync(bool dark)
    {
        Cell[][] cells = await VirtualScreen.CaptureAsync(static _ => { }, dark).ConfigureAwait(true);

        VirtualScreen.Check(cells, "■", _symbol);
    }

    /// <summary>
    /// In the light theme the terminal panel is white, like the editor.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task LightThemeTerminalIsWhiteAsync()
    {
        Cell[][] cells = await VirtualScreen.CaptureAsync(static _ => { }, dark: false).ConfigureAwait(true);

        (int row, int column) = VirtualScreen.Find(cells, "> ");
        cells[row][column].Attribute.GetValueOrDefault().Background.Should().Be(new Color(0xFFFFFF));
        cells[row - 1][column].Attribute.GetValueOrDefault().Background.Should().Be(new Color(0xFFFFFF));
    }
}
