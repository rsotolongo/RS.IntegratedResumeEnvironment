using System.Text.Json;
using Microsoft.Extensions.Logging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Domain.Terminal;
using RS.IntegratedResumeEnvironment.Infrastructure.Local;
using RS.IntegratedResumeEnvironment.Infrastructure.Logging;
using RS.IntegratedResumeEnvironment.Infrastructure.Parsing;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Sources;

internal sealed class LocalCommandScriptSource(LocalDataReader reader, ILogger<LocalCommandScriptSource> logger) : ICommandScriptSource
{
    private const string _localFile = "terminalCommands.json";

    public async Task<Result<IReadOnlyList<ApplicationScript>, Error>> GetAsync(CancellationToken ct)
    {
        try
        {
            using JsonDocument document = await reader.ReadDocumentAsync(_localFile, ct).ConfigureAwait(false);
            return Result<IReadOnlyList<ApplicationScript>, Error>.Success(CommandScriptParser.Parse(document.RootElement));
        }
        catch (Exception exception) when (ExpectedFailures.IsLocal(exception))
        {
            logger.LocalFailed(exception, _localFile, "the terminal scripts");
            return SourceErrors.Unavailable("The terminal scripts", _localFile);
        }
    }
}
