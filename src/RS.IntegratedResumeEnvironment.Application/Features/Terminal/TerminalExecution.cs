using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Application.Features.Terminal;

internal sealed record TerminalExecution(IReadOnlyList<OutputLine> Lines, bool Clear, bool OpensResultScreen);
