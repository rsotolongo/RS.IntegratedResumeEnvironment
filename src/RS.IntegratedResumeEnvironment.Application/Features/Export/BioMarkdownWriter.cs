using System.Text;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal static class BioMarkdownWriter
{
    public static string Write(BioDocument document)
    {
        StringBuilder text = new();
        text.Append("# ").Append(document.Title).Append("\n\n").Append(document.Subtitle).Append('\n');
        foreach (BioSection section in document.Sections)
        {
            text.Append("\n## ").Append(section.Heading).Append("\n\n");
            foreach (string line in section.Lines)
            {
                text.Append(line.TrimStart().StartsWith("- ", StringComparison.Ordinal) ? line.TrimStart() : line).Append('\n');
            }
        }

        return text.ToString();
    }
}
