using RS.IntegratedResumeEnvironment.Application.Features.Bio;
using RS.IntegratedResumeEnvironment.Application.Ui.Screens;
using SkiaSharp;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal static class BioPdfWriter
{
    private const int _margin = 48;
    private const int _width = 612;
    private const int _height = 792;
    private const int _lineHeight = 14;
    private const int _linesPerPage = (_height - (2 * _margin)) / _lineHeight;

    public static byte[] Write(BioDocument bio)
    {
        using MemoryStream stream = new();
        using var pdf = SKDocument.CreatePdf(stream);
        using var typeface = SKTypeface.FromFamilyName("monospace");
        using SKFont font = new(typeface, 10);
        using SKPaint paint = new() { IsAntialias = true, Color = SKColors.Black };

        IEnumerable<string> lines = new[] { bio.Title, bio.Subtitle }
            .Concat(bio.Sections.SelectMany(static section => new[] { string.Empty, section.Heading }.Concat(section.Lines)))
            .SelectMany(static line => TextWrap.Wrap(line, 84));
        foreach (string[] page in lines.Chunk(_linesPerPage))
        {
            SKCanvas canvas = pdf.BeginPage(_width, _height);
            for (int row = 0; row < page.Length; row++)
            {
                canvas.DrawText(page[row], _margin, _margin + (row * _lineHeight), SKTextAlign.Left, font, paint);
            }

            pdf.EndPage();
        }

        pdf.Close();
        return stream.ToArray();
    }
}
