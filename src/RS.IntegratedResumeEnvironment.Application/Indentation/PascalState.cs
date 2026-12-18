namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal sealed class PascalState
{
    public int Depth { get; set; }

    public int Declaration { get; set; }

    public bool InBlockComment { get; set; }
}
