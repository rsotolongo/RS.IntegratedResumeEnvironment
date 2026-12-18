using System.Text.Json;
using Polly;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Local;

internal static class ExpectedFailures
{
    public static bool IsLive(Exception exception)
    {
        return exception switch
        {
            HttpRequestException or TimeoutException or ExecutionRejectedException => true,
            OperationCanceledException or JsonException => true,
            KeyNotFoundException or InvalidOperationException or FormatException => true,
            _ => false,
        };
    }

    public static bool IsLocal(Exception exception)
    {
        return exception switch
        {
            IOException or UnauthorizedAccessException => true,
            JsonException or KeyNotFoundException or InvalidOperationException => true,
            _ => false,
        };
    }
}
