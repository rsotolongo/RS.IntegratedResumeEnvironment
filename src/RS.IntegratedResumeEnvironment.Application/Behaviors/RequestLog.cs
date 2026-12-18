using Microsoft.Extensions.Logging;

namespace RS.IntegratedResumeEnvironment.Application.Behaviors;

internal static partial class RequestLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Handled {Request} succeeded={Succeeded} in {ElapsedMs} ms")]
    public static partial void Handled(this ILogger logger, string request, bool succeeded, double elapsedMs);

    [LoggerMessage(Level = LogLevel.Error, Message = "Background work failed")]
    public static partial void BackgroundWorkFailed(this ILogger logger, Exception exception);
}
