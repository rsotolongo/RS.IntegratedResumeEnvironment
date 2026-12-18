using System.Xml.Linq;
using RS.IntegratedResumeEnvironment.Application.Features.Bio;

namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal static class BioXmlWriter
{
    public static string Write(BioDocument document)
    {
        XElement root = new(
            "bio",
            new XAttribute("title", document.Title),
            new XAttribute("subtitle", document.Subtitle),
            document.Sections.Select(static section => new XElement(
                "section",
                new XAttribute("heading", section.Heading),
                section.Lines.Select(static line => new XElement("line", line)))));
        return "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n" + root.ToString(SaveOptions.None) + "\n";
    }
}
