namespace RS.IntegratedResumeEnvironment.Application.Features.Export;

internal static class ExportFormatNames
{
    public static ExportFormat? Parse(string name)
    {
        return name switch
        {
            "json" => ExportFormat.Json,
            "md" => ExportFormat.Markdown,
            "xml" => ExportFormat.Xml,
            "pdf" => ExportFormat.Pdf,
            "docx" => ExportFormat.Docx,
            _ => null,
        };
    }
}
