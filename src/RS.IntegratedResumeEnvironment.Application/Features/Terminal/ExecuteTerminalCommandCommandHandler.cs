using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Application.Features.Terminal;

internal sealed class ExecuteTerminalCommandCommandHandler : ICommandHandler<ExecuteTerminalCommandCommand, Result<TerminalExecution, Error>>
{
    public Task<Result<TerminalExecution, Error>> HandleAsync(ExecuteTerminalCommandCommand command, CancellationToken ct)
    {
        string input = command.Input.Trim();
        return Task.FromResult(Execute(command.Script, input));
    }

    private static Result<TerminalExecution, Error> Execute(ApplicationScript script, string input)
    {
        if (string.Equals(input, "clear", StringComparison.Ordinal))
        {
            return new TerminalExecution([], Clear: true, OpensResultScreen: false);
        }

        if (string.Equals(input, "help", StringComparison.Ordinal))
        {
            return new TerminalExecution(HelpLines.For(script), Clear: false, OpensResultScreen: false);
        }

        CommandScript? found = script.Find(input);
        return found is null
            ? TerminalErrors.CommandNotFound(input)
            : new TerminalExecution(found.Output, Clear: false, found.OpensResultScreen);
    }
}
