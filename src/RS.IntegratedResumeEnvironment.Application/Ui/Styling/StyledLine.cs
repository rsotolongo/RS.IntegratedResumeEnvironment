namespace RS.IntegratedResumeEnvironment.Application.Ui.Styling;

internal sealed record StyledLine(IReadOnlyList<StyledSpan> Spans)
{
    public static StyledLine Plain(string text)
    {
        return new StyledLine([new StyledSpan(text, SpanStyle.Normal)]);
    }

    public static StyledLine Of(string text, SpanStyle style)
    {
        return new StyledLine([new StyledSpan(text, style)]);
    }
}
