namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal sealed class TagState
{
    public bool Comment { get; set; }

    public bool Declaration { get; set; }

    public string? OpenName { get; set; }

    public string Quote { get; set; } = string.Empty;

    public string? Embedded { get; set; }

    public BraceState Braces { get; set; } = new();
}
