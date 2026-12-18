using System.Text.Json;
using RS.IntegratedResumeEnvironment.Domain.Content;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Parsing;

internal static class ContentTreeParser
{
    public static IReadOnlyList<ApplicationEntry> Parse(JsonElement catalog)
    {
        List<ApplicationEntry> entries = [];
        foreach (JsonElement item in catalog.EnumerateArray())
        {
            string name = item.GetProperty("name").GetString() ?? throw new JsonException("Application without a name.");
            entries.Add(new ApplicationEntry(name, ParseFolder(item.GetProperty("folder_content"))));
        }

        return entries;
    }

    private static FolderNode ParseFolder(JsonElement element)
    {
        string name = element.GetProperty("name").GetString() ?? throw new JsonException("Folder without a name.");
        List<FolderNode> folders = [];
        List<FileNode> files = [];
        foreach (JsonElement child in element.GetProperty("folder_content").EnumerateArray())
        {
            if (string.Equals(child.GetProperty("type").GetString(), "folder", StringComparison.Ordinal))
            {
                folders.Add(ParseFolder(child));
            }
            else
            {
                files.Add(ParseFile(child));
            }
        }

        return new FolderNode(name, folders, files);
    }

    private static FileNode ParseFile(JsonElement element)
    {
        string name = element.GetProperty("name").GetString() ?? throw new JsonException("File without a name.");
        List<string> lines = [];
        foreach (JsonElement line in element.GetProperty("file_content").EnumerateArray())
        {
            lines.Add(line.GetString() ?? string.Empty);
        }

        return new FileNode(name, lines);
    }
}
