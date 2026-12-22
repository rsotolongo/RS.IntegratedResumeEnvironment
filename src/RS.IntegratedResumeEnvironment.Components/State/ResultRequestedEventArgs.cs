using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Components.State;

internal sealed class ResultRequestedEventArgs(ApplicationScript script) : EventArgs
{
    public ApplicationScript Script { get; } = script;
}
