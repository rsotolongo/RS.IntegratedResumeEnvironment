using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Styling;

internal static class SpanPalette
{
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
        Color backdrop = new(in background);
        return new Terminal.Gui.Drawing.Attribute(in foreground, in backdrop);
    }

    private static Terminal.Gui.Drawing.Attribute StyleOf(View view, SpanStyle style, Terminal.Gui.Drawing.Attribute normal)
    {
        return style switch
        {
            SpanStyle.Keyword => view.GetAttributeForRole(VisualRole.CodeKeyword),
            SpanStyle.Comment => view.GetAttributeForRole(VisualRole.CodeComment),
            SpanStyle.StringLiteral => view.GetAttributeForRole(VisualRole.CodeString),
            SpanStyle.Number => view.GetAttributeForRole(VisualRole.CodeNumber),
            SpanStyle.TypeName => view.GetAttributeForRole(VisualRole.CodeType),
            SpanStyle.Heading => view.GetAttributeForRole(VisualRole.HotNormal),
            SpanStyle.Bold => new Terminal.Gui.Drawing.Attribute(normal.Foreground, normal.Background, TextStyle.Bold),
            SpanStyle.Dim => new Terminal.Gui.Drawing.Attribute(ColorName16.DarkGray, normal.Background),
            SpanStyle.Cyan => Colored(ColorName16.BrightCyan, normal),
            SpanStyle.Red => Colored(ColorName16.BrightRed, normal),
            SpanStyle.Green => Colored(ColorName16.BrightGreen, normal),
            SpanStyle.Blue => Colored(ColorName16.BrightBlue, normal),
            SpanStyle.Magenta => Colored(ColorName16.BrightMagenta, normal),
            SpanStyle.Yellow => Colored(ColorName16.BrightYellow, normal),
            SpanStyle.Black => Colored(ColorName16.Black, normal),
            SpanStyle.Normal => normal,
            _ => normal,
        };
    }

    private static Terminal.Gui.Drawing.Attribute Colored(ColorName16 foreground, Terminal.Gui.Drawing.Attribute normal)
    {
        Color color = new(in foreground);
        Color backdrop = normal.Background;
        return new Terminal.Gui.Drawing.Attribute(in color, in backdrop);
    }
}
