using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Application.Features.Terminal;

internal sealed class GetRunCommandQueryHandler : IQueryHandler<GetRunCommandQuery, Result<CommandScript, Error>>
{
    public Task<Result<CommandScript, Error>> HandleAsync(GetRunCommandQuery query, CancellationToken ct)
    {
        CommandScript? command = query.Script.Commands.FirstOrDefault(static candidate => candidate.OpensResultScreen)
            ?? query.Script.Commands.FirstOrDefault(static candidate => candidate.IsDefault);
        if (command is null)
        {
            return Task.FromResult<Result<CommandScript, Error>>(TerminalErrors.NothingToRun);
        }

        return Task.FromResult<Result<CommandScript, Error>>(command);
    }
}
