using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Ui.Styling;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Screens;

internal static class BusinessCardScreen
{
    private const int _innerWidth = 54;

    public static List<StyledLine> Render(BusinessCard card)
    {
        ArgumentNullException.ThrowIfNull(card);
        return
        [
            StyledLine.Plain(string.Empty),
            StyledLine.Of("  ╔" + new string('═', _innerWidth) + "╗", SpanStyle.Cyan),
            Row(string.Empty, SpanStyle.Normal),
            Row(card.FullName, SpanStyle.Heading),
            Row(card.Headline ?? string.Empty, SpanStyle.Dim),
            Row(string.Empty, SpanStyle.Normal),
            Row("Phone    " + (card.Phone ?? "-"), SpanStyle.Normal),
            Row("Email    " + (card.Email ?? "-"), SpanStyle.Normal),
            Row("Website  " + (card.Website ?? "-"), SpanStyle.Normal),
            Row(string.Empty, SpanStyle.Normal),
            StyledLine.Of("  ╚" + new string('═', _innerWidth) + "╝", SpanStyle.Cyan),
        ];
    }

    private static StyledLine Row(string text, SpanStyle style)
    {
        string content = text.Length > _innerWidth - 4 ? text[..(_innerWidth - 4)] : text;
        return new StyledLine(
        [
            new StyledSpan("  ║", SpanStyle.Cyan),
            new StyledSpan("  " + content.PadRight(_innerWidth - 2), style),
            new StyledSpan("║", SpanStyle.Cyan),
        ]);
    }
}
