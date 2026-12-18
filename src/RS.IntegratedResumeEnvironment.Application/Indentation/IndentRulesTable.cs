namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal static class IndentRulesTable
{
    private static readonly Dictionary<string, IndentRules> ByName = new(StringComparer.OrdinalIgnoreCase)
    {
        ["composer.json"] = Braces("    ", continuation: false),
        ["composer.lock"] = Braces("    ", continuation: false),
    };

    private static readonly Dictionary<string, IndentRules> ByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        ["php"] = Braces("    ", hashComments: true),
        ["cs"] = Braces("    "),
        ["ts"] = Braces("  ", hang: true),
        ["js"] = Braces("  ", hang: true),
        ["mjs"] = Braces("  ", hang: true),
        ["css"] = Braces("  ", continuation: false),
        ["json"] = Braces("  ", continuation: false),
        ["lock"] = Braces("  ", continuation: false),
        ["caddyfile"] = Braces("\t", hashComments: true, continuation: false),
        ["local"] = Braces("\t", hashComments: true, continuation: false),
        ["tf"] = Braces("  ", hashComments: true, continuation: false),
        ["hcl"] = Braces("  ", hashComments: true, continuation: false),
        ["prettierrc"] = Braces("  ", continuation: false),
        ["pas"] = new IndentRules(IndentFamily.Pascal, "  "),
        ["pp"] = new IndentRules(IndentFamily.Pascal, "  "),
        ["inc"] = new IndentRules(IndentFamily.Pascal, "  "),
        ["lpr"] = new IndentRules(IndentFamily.Pascal, "  "),
        ["dpr"] = new IndentRules(IndentFamily.Pascal, "  "),
        ["xml"] = new IndentRules(IndentFamily.Tags, "  "),
        ["csproj"] = new IndentRules(IndentFamily.Tags, "  "),
        ["props"] = new IndentRules(IndentFamily.Tags, "  "),
        ["slnx"] = new IndentRules(IndentFamily.Tags, "  "),
        ["conf"] = new IndentRules(IndentFamily.Tags, "    "),
        ["htaccess"] = new IndentRules(IndentFamily.Tags, "    "),
        ["html"] = new IndentRules(IndentFamily.Tags, "  ", VoidElements: true),
        ["vue"] = new IndentRules(IndentFamily.Tags, "  ", VoidElements: true, FlushEmbedded: true),
    };

    public static IndentRules? ForFile(string fileName)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        if (ByName.TryGetValue(fileName, out IndentRules? named))
        {
            return named;
        }

        int dot = fileName.LastIndexOf('.');
        string extension = dot >= 0 ? fileName[(dot + 1)..] : fileName;
        return ByExtension.GetValueOrDefault(extension);
    }

    private static IndentRules Braces(string unit, bool hashComments = false, bool continuation = true, bool hang = false)
    {
        return new IndentRules(IndentFamily.Braces, unit, hashComments, continuation, hang);
    }
}
