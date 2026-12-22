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

    private static readonly HashSet<string> ImageExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        "ico", "jpg", "jpeg", "png", "gif", "bmp", "webp",
    };

    public static string LanguageOf(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        return Languages.TryGetValue(ExtensionOf(fileName), out string? language) ? language : PlainText;
    }

    public static bool IsImage(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        return ImageExtensions.Contains(ExtensionOf(fileName));
    }

    private static string ExtensionOf(string fileName)
    {
        int dot = fileName.LastIndexOf('.');
        return dot >= 0 ? fileName[(dot + 1)..] : string.Empty;
    }
}
