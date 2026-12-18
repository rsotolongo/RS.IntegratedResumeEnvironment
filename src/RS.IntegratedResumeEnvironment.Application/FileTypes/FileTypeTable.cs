namespace RS.IntegratedResumeEnvironment.Application.FileTypes;

internal static class FileTypeTable
{
    public const string PlainText = "text";

    public const string Pascal = "pascal";

    private static readonly Dictionary<string, string> Languages = new(StringComparer.OrdinalIgnoreCase)
    {
        ["cs"] = "csharp",
        ["php"] = "php",
        ["ts"] = "typescript",
        ["js"] = "javascript",
        ["mjs"] = "javascript",
        ["vue"] = "html",
        ["html"] = "html",
        ["xml"] = "html",
        ["csproj"] = "html",
        ["props"] = "html",
        ["slnx"] = "html",
        ["css"] = "css",
        ["json"] = "json",
        ["pas"] = Pascal,
        ["pp"] = Pascal,
        ["lpr"] = Pascal,
        ["dpr"] = Pascal,
        ["inc"] = Pascal,
        ["py"] = "python",
        ["java"] = "java",
        ["go"] = "go",
        ["rs"] = "rust",
        ["c"] = "c",
        ["h"] = "c",
        ["sh"] = "shell",
        ["md"] = "markdown",
        ["tf"] = "terraform",
        ["asm"] = "asm",
        ["pl"] = "prolog",
    };

    public static string LanguageOf(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        int dot = fileName.LastIndexOf('.');
        return dot >= 0 && Languages.TryGetValue(fileName[(dot + 1)..], out string? language) ? language : PlainText;
    }
}
