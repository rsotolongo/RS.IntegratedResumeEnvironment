namespace RS.IntegratedResumeEnvironment.Application.Rendering;

/// <summary>
/// A line of styled text.
/// </summary>
/// <param name="Spans">The runs of the line, left to right.</param>
public sealed record StyledLine(IReadOnlyList<StyledSpan> Spans)
{
    /// <summary>
    /// Creates an unstyled line.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The line.</returns>
    public static StyledLine Plain(string text)
    {
        return new StyledLine([new StyledSpan(text, SpanStyle.Normal)]);
    }

    /// <summary>
    /// Creates a line with one style.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="style">The style.</param>
    /// <returns>The line.</returns>
    public static StyledLine Of(string text, SpanStyle style)
    {
        return new StyledLine([new StyledSpan(text, style)]);
    }
}
