namespace RS.IntegratedResumeEnvironment.Application.Indentation;

internal sealed record IndentRules(
    IndentFamily Family,
    string Unit,
    bool HashComments = false,
    bool Continuation = false,
    bool Hang = false,
    bool VoidElements = false,
    bool FlushEmbedded = false);
