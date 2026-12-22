using RS.IntegratedResumeEnvironment.Application.Rendering;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;

namespace RS.IntegratedResumeEnvironment.Console.Ui.Styling;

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
        if (span.Background is not { } background)
        {
            return styled;
        }

        Color foreground = styled.Foreground;
        Color backdrop = Backgrounds.GetValueOrDefault(background, normal.Background);
        return new Terminal.Gui.Drawing.Attribute(in foreground, in backdrop);
    }

    private static Terminal.Gui.Drawing.Attribute StyleOf(View view, SpanStyle style, Terminal.Gui.Drawing.Attribute normal)
    {
        return style switch
        {
            SpanStyle.Keyword => view.GetAttributeForRole(VisualRole.HotNormal),
            SpanStyle.Comment => view.GetAttributeForRole(VisualRole.CodeComment),
            SpanStyle.StringLiteral => normal,
            SpanStyle.Number => normal,
            SpanStyle.TypeName => normal,
            SpanStyle.Heading => view.GetAttributeForRole(VisualRole.HotNormal),
            SpanStyle.Bold => new Terminal.Gui.Drawing.Attribute(normal.Foreground, normal.Background, TextStyle.Bold),
            SpanStyle.Dim => new Terminal.Gui.Drawing.Attribute(in Vga.DarkGray, normal.Background),
            SpanStyle.Cyan => Colored(Vga.BrightCyan, normal),
            SpanStyle.Red => Colored(Vga.BrightRed, normal),
            SpanStyle.Green => Colored(Vga.BrightGreen, normal),
            SpanStyle.Blue => Colored(Vga.BrightBlue, normal),
            SpanStyle.Magenta => Colored(Vga.BrightMagenta, normal),
            SpanStyle.Yellow => Colored(Vga.BrightYellow, normal),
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
