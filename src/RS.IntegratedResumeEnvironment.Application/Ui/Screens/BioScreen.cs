using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Ui.Styling;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Screens;

internal static class BioScreen
{
    public static List<StyledLine> Render(BioDocument document, int width)
    {
        ArgumentNullException.ThrowIfNull(document);
        List<StyledLine> lines =
        [
            StyledLine.Of(document.Title, SpanStyle.Yellow),
            StyledLine.Of(document.Subtitle, SpanStyle.Yellow),
        ];
        foreach (BioSection section in document.Sections)
        {
            lines.Add(StyledLine.Plain(string.Empty));
            lines.Add(StyledLine.Of("▌ " + section.Heading.ToUpperInvariant(), SpanStyle.Cyan));
            lines.Add(StyledLine.Plain(string.Empty));
            lines.AddRange(section.Lines.SelectMany(line => TextWrap.Wrap(line, width)).Select(static line => StyledLine.Plain(line)));
        }

        return lines;
    }
}
