using System.Globalization;
using System.Net;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Tools;

internal static class ToolHttp
{
    public static async Task<Result<string, Error>> PostAsync(HttpClient client, string service, Uri address, HttpContent content, CancellationToken ct)
    {
        try
        {
            using HttpResponseMessage response = await client.PostAsync(address, content, ct).ConfigureAwait(false);
            string text = await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            return response.IsSuccessStatusCode ? text : ToolErrors.ServiceFailed(service, Describe(response.StatusCode, response.Headers.RetryAfter?.Delta));
        }
        catch (Exception exception) when (!ct.IsCancellationRequested && exception is HttpRequestException or TimeoutException or OperationCanceledException or Polly.ExecutionRejectedException)
        {
            return ToolErrors.ServiceFailed(service, "cannot reach the service or it took too long to answer.");
        }
    }

    private static string Describe(HttpStatusCode status, TimeSpan? retryAfter)
    {
        string text = $"HTTP {status:D}.";
        return status is HttpStatusCode.TooManyRequests && retryAfter is { } delay
            ? string.Create(CultureInfo.InvariantCulture, $"{text} Try again in about {Math.Ceiling(delay.TotalMinutes)} minute(s).")
            : text;
    }
}
