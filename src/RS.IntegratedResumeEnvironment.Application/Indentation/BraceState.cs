namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal sealed class BraceState
{
    public bool Comment { get; set; }

    public bool Template { get; set; }

    public int? ChainFrom { get; set; }

    public bool ChainSettled { get; set; }

    public bool Hanging { get; set; }

    public bool ChainHung { get; set; }

    public List<int> Levels { get; } = [];

    public int Depth => Levels.Sum();
}
