using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Application.Features.Terminal;

internal sealed record ExecuteTerminalCommandCommand(ApplicationScript Script, string Input) : ICommand<Result<TerminalExecution, Error>>;
