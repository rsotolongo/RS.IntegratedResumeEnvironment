using RS.IntegratedResumeEnvironment.Domain.Terminal;
using Terminal.Gui.Drawing;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Styling;

internal static class OutputLineMapper
{
    public static StyledLine Map(OutputLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new StyledLine([.. line.Spans.Select(static span => new StyledSpan(span.Text, StyleOf(span), BackgroundOf(span.Background)))]);
    }

    private static SpanStyle StyleOf(OutputSpan span)
    {
        return span.Color switch
        {
            "red" => SpanStyle.Red,
            "green" => SpanStyle.Green,
            "blue" => SpanStyle.Blue,
            "magenta" => SpanStyle.Magenta,
            "yellow" => SpanStyle.Yellow,
            "cyan" => SpanStyle.Cyan,
            "black" => SpanStyle.Black,
            "muted" => SpanStyle.Dim,
            _ => FallbackStyle(span),
        };
    }

    private static SpanStyle FallbackStyle(OutputSpan span)
    {
        if (span.Bold)
        {
            return SpanStyle.Bold;
        }

        return span.Dim ? SpanStyle.Dim : SpanStyle.Normal;
    }

    private static ColorName16? BackgroundOf(string? background)
    {
        return background switch
        {
            "cyan" => ColorName16.Cyan,
            "green" => ColorName16.Green,
            "blue" => ColorName16.Blue,
            _ => null,
        };
    }
}
