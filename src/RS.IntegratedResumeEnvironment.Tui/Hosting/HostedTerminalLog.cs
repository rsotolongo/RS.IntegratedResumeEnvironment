using Microsoft.Extensions.Logging;

namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

internal static partial class HostedTerminalLog
{
    [LoggerMessage(Level = LogLevel.Critical, Message = "The terminal screens stopped")]
    public static partial void TerminalFailed(this ILogger logger, Exception exception);
}
