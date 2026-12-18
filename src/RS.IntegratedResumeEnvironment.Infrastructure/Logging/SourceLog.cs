using Microsoft.Extensions.Logging;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Logging;

internal static partial class SourceLog
{
    [LoggerMessage(Level = LogLevel.Warning, Message = "Live request for {What} failed; using local data")]
    public static partial void LiveFailed(this ILogger logger, Exception exception, string what);

    [LoggerMessage(Level = LogLevel.Error, Message = "Local file {File} for {What} could not be read")]
    public static partial void LocalFailed(this ILogger logger, Exception exception, string file, string what);

    [LoggerMessage(Level = LogLevel.Information, Message = "Loaded {What} from {Origin}")]
    public static partial void Loaded(this ILogger logger, string what, DataOrigin origin);
}
