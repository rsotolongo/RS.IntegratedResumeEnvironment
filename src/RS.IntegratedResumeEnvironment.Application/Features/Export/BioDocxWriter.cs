using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal static class BioDocxWriter
{
    public static byte[] Write(BioDocument bio)
    {
        using MemoryStream stream = new();
        using (var file = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            Body body = new(ParagraphFor(bio.Title, "36"), ParagraphFor(bio.Subtitle));
            foreach (BioSection section in bio.Sections)
            {
                body.AppendChild(ParagraphFor(section.Heading, "28"));
                foreach (string line in section.Lines)
                {
                    body.AppendChild(ParagraphFor(line));
                }
            }

            Document document = new();
            document.AppendChild(body);
            file.AddMainDocumentPart().Document = document;
        }

        return stream.ToArray();
    }

    private static Paragraph ParagraphFor(string value, string? headingSize = null)
    {
        Run run = new();
        run.AppendChild(new Text(value) { Space = SpaceProcessingModeValues.Preserve });
        if (headingSize is not null)
        {
            run.RunProperties = new RunProperties(new Bold(), new FontSize { Val = headingSize });
        }

        Paragraph paragraph = new();
        paragraph.AppendChild(run);
        return paragraph;
    }
}
