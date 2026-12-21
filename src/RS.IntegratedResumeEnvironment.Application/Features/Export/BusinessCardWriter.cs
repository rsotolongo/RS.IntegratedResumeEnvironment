using System.Text;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Ui.Screens;
using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using SkiaSharp;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal static class BusinessCardWriter
{
    public static byte[] Write(BusinessCard card, string format)
    {
        return format switch
        {
            "vcf" => Encoding.UTF8.GetBytes(VCard(card)),
            "jpg" => Image(card, SKEncodedImageFormat.Jpeg),
            "png" => Image(card, SKEncodedImageFormat.Png),
            _ => throw new ArgumentOutOfRangeException(nameof(format)),
        };
    }

    private static byte[] Image(BusinessCard card, SKEncodedImageFormat format)
    {
        const int padding = 28;
        const int lineHeight = 28;
        List<StyledLine> lines = BusinessCardScreen.Render(card);
        using var typeface = SKTypeface.FromFamilyName("monospace");
        using SKFont font = new(typeface, 20);
        using SKPaint paint = new() { IsAntialias = true };
        IEnumerable<string> text = lines.Select(static line => string.Concat(line.Spans.Select(static span => span.Text)));
        float widest = text.Max(line => font.MeasureText(line));
        int width = Convert.ToInt32(Math.Ceiling(widest)) + (2 * padding);
        using var surface = SKSurface.Create(new SKImageInfo(width, (lines.Count * lineHeight) + (2 * padding)));
        surface.Canvas.Clear(new SKColor(18, 24, 36));
        for (int row = 0; row < lines.Count; row++)
        {
            float x = padding;
            foreach (StyledSpan span in lines[row].Spans)
            {
                paint.Color = span switch
                {
                    { Style: SpanStyle.Cyan } => new SKColor(118, 225, 243),
                    { Style: SpanStyle.Green } => new SKColor(144, 232, 166),
                    { Style: SpanStyle.Yellow } => new SKColor(255, 227, 138),
                    { Style: SpanStyle.Dim } => new SKColor(152, 163, 183),
                    _ => SKColors.White,
                };
                surface.Canvas.DrawText(span.Text, x, padding + ((row + 1) * lineHeight), SKTextAlign.Left, font, paint);
                x += font.MeasureText(span.Text);
            }
        }

        using SKImage image = surface.Snapshot();
        using SKData data = image.Encode(format, 95) ?? throw new InvalidOperationException("Image encoding failed.");
        return data.ToArray();
    }

    private static string VCard(BusinessCard card)
    {
        List<string> lines = ["BEGIN:VCARD", "VERSION:4.0", "FN:" + Escape(card.FullName)];
        if (!string.IsNullOrWhiteSpace(card.Email))
        {
            lines.Add("EMAIL:" + Escape(card.Email));
        }

        string digits = string.Concat((card.Phone ?? string.Empty).Where(static character => char.IsAsciiDigit(character) || character == '+'));
        if (digits.Length > 0)
        {
            lines.Add(digits.StartsWith('+') ? "TEL;VALUE=uri:tel:" + digits : "TEL:" + digits);
        }

        if (Uri.TryCreate(card.Website, UriKind.Absolute, out Uri? website))
        {
            lines.Add("URL:" + website.AbsoluteUri);
        }

        lines.Add("END:VCARD");
        return string.Join("\r\n", lines.Select(Fold)) + "\r\n";
    }

    private static string Escape(string text)
    {
        return text.Replace("\\", "\\\\", StringComparison.Ordinal)
            .ReplaceLineEndings("\\n")
            .Replace(",", "\\,", StringComparison.Ordinal)
            .Replace(";", "\\;", StringComparison.Ordinal);
    }

    private static string Fold(string line)
    {
        const int maxBytes = 75;
        StringBuilder folded = new();
        int bytes = 0;
        foreach (Rune rune in line.EnumerateRunes())
        {
            if (bytes + rune.Utf8SequenceLength > maxBytes)
            {
                folded.Append("\r\n ");
                bytes = 1;
            }

            folded.Append(rune.ToString());
            bytes += rune.Utf8SequenceLength;
        }

        return folded.ToString();
    }
}
