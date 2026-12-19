using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Ui.Styling;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Screens;

internal static class BusinessCardScreen
{
    private const int _width = 64;
    private const int _boxWidth = 52;
    private const string _tagline = "Always driven by curiosity and guided by logic.";

    public static List<StyledLine> Render(BusinessCard card)
    {
        ArgumentNullException.ThrowIfNull(card);
        List<StyledLine> lines = [StyledLine.Plain(string.Empty), Tab(), Rule(), StyledLine.Plain(string.Empty)];
        lines.AddRange(Code(card));
        lines.Add(StyledLine.Plain(string.Empty));
        lines.AddRange(Terminal());
        lines.Add(StyledLine.Plain(string.Empty));
        lines.Add(Footer());
        return lines;
    }

    private static StyledLine Tab()
    {
        return new StyledLine(
        [
            new StyledSpan("  </>", SpanStyle.Cyan),
            new StyledSpan("  │  ", SpanStyle.Dim),
            new StyledSpan("C# ", SpanStyle.Cyan),
            new StyledSpan("SoftwareEngineer.cs", SpanStyle.Normal),
            new StyledSpan("  ×", SpanStyle.Dim),
        ]);
    }

    private static StyledLine Rule()
    {
        return StyledLine.Of("  " + new string('─', _width), SpanStyle.Dim);
    }

    private static List<StyledLine> Code(BusinessCard card)
    {
        return
        [
            Numbered(1, new StyledSpan("// " + (card.Headline ?? "Software Engineer"), SpanStyle.Green)),
            Numbered(2, new StyledSpan("// " + _tagline, SpanStyle.Green)),
            Numbered(3, new StyledSpan("public sealed record ", SpanStyle.Cyan), new StyledSpan("SoftwareEngineer", SpanStyle.Normal)),
            Numbered(4, new StyledSpan("{", SpanStyle.Normal)),
            Property(5, "Name", card.FullName),
            Property(6, "Email", card.Email ?? "-"),
            Property(7, "Phone", card.Phone ?? "-"),
            Property(8, "Portfolio", card.Website ?? "-"),
            Numbered(9, new StyledSpan("}", SpanStyle.Normal)),
        ];
    }

    private static StyledLine Property(int number, string name, string value)
    {
        return Numbered(
            number,
            new StyledSpan("    public string ", SpanStyle.Cyan),
            new StyledSpan(name.PadRight(10), SpanStyle.Normal),
            new StyledSpan("⇒ ", SpanStyle.Cyan),
            new StyledSpan("\"" + value + "\"", SpanStyle.Yellow),
            new StyledSpan(";", SpanStyle.Normal));
    }

    private static StyledLine Numbered(int number, params StyledSpan[] spans)
    {
        string label = number.ToString(System.Globalization.CultureInfo.InvariantCulture).PadLeft(3) + "   ";
        return new StyledLine([new StyledSpan(label, SpanStyle.Dim), .. spans]);
    }

    private static List<StyledLine> Terminal()
    {
        const string title = " ▣ TERMINAL ";
        return
        [
            StyledLine.Of("  ╭─" + title + new string('─', _boxWidth - title.Length - 5) + " × ─╮", SpanStyle.Cyan),
            Boxed(new StyledSpan(" ❯ ", SpanStyle.Cyan), new StyledSpan("dotnet build", SpanStyle.Normal)),
            Boxed(new StyledSpan(" Build succeeded. 0 Warning(s). 0 Error(s).", SpanStyle.Green)),
            StyledLine.Of("  ╰" + new string('─', _boxWidth) + "╯", SpanStyle.Cyan),
        ];
    }

    private static StyledLine Boxed(params StyledSpan[] content)
    {
        int used = content.Sum(static span => span.Text.Length);
        return new StyledLine(
        [
            new StyledSpan("  │", SpanStyle.Cyan),
            .. content,
            new StyledSpan(new string(' ', Math.Max(0, _boxWidth - used)), SpanStyle.Normal),
            new StyledSpan("│", SpanStyle.Cyan),
        ]);
    }

    private static StyledLine Footer()
    {
        return new StyledLine(
        [
            new StyledSpan("  ◆ RS/new-feature", SpanStyle.Cyan),
            new StyledSpan("  │  ", SpanStyle.Dim),
            new StyledSpan(new string('━', 12), SpanStyle.Cyan),
            new StyledSpan(new string('━', 24), SpanStyle.Dim),
        ]);
    }
}
