using RS.IntegratedResumeEnvironment.Application.Rendering;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;

namespace RS.IntegratedResumeEnvironment.Tui.Styling;

internal static class SpanPalette
{
    private static readonly Dictionary<SpanStyle, Color> Backgrounds = new()
    {
        [SpanStyle.Cyan] = Vga.Cyan,
        [SpanStyle.Green] = Vga.Green,
        [SpanStyle.Blue] = Vga.Blue,
    };

    public static Terminal.Gui.Drawing.Attribute Resolve(View view, StyledSpan span)
    {
        ArgumentNullException.ThrowIfNull(view);
        ArgumentNullException.ThrowIfNull(span);
        Terminal.Gui.Drawing.Attribute normal = view.GetAttributeForRole(VisualRole.Normal);
        Terminal.Gui.Drawing.Attribute styled = StyleOf(view, span.Style, normal);
        Color backdrop = span.Background is { } background ? Backgrounds.GetValueOrDefault(background, normal.Background) : normal.Background;
        Color foreground = Contrast.Readable(styled.Foreground, backdrop);
        return new Terminal.Gui.Drawing.Attribute(in foreground, in backdrop, styled.Style);
    }

    private static Terminal.Gui.Drawing.Attribute StyleOf(View view, SpanStyle style, Terminal.Gui.Drawing.Attribute normal)
    {
        bool light = normal.Background == Vga.White;
        return style switch
        {
            SpanStyle.Keyword => view.GetAttributeForRole(VisualRole.HotNormal),
            SpanStyle.Comment => view.GetAttributeForRole(VisualRole.CodeComment),
            SpanStyle.StringLiteral => normal,
            SpanStyle.Number => normal,
            SpanStyle.TypeName => normal,
            SpanStyle.Heading => view.GetAttributeForRole(VisualRole.HotNormal),
            SpanStyle.Bold => new Terminal.Gui.Drawing.Attribute(normal.Foreground, normal.Background, TextStyle.Bold),
            SpanStyle.Dim => Colored(light ? Vga.DarkGray : Vga.DimGray, normal),
            SpanStyle.Cyan => Colored(light ? Vga.DarkCyan : Vga.BrightCyan, normal),
            SpanStyle.Red => Colored(light ? Vga.Red : Vga.LightRed, normal),
            SpanStyle.Green => Colored(light ? Vga.DarkGreen : Vga.BrightGreen, normal),
            SpanStyle.Blue => Colored(light ? Vga.Blue : Vga.LightBlue, normal),
            SpanStyle.Magenta => Colored(light ? Vga.DarkMagenta : Vga.BrightMagenta, normal),
            SpanStyle.Yellow => Colored(light ? Vga.DarkYellow : Vga.BrightYellow, normal),
            SpanStyle.Black => Colored(Vga.Black, normal),
            SpanStyle.Normal => normal,
            _ => normal,
        };
    }

    private static Terminal.Gui.Drawing.Attribute Colored(Color foreground, Terminal.Gui.Drawing.Attribute normal)
    {
        Color color = foreground;
        Color backdrop = normal.Background;
        return new Terminal.Gui.Drawing.Attribute(in color, in backdrop);
    }
}
