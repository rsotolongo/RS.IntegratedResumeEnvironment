using System.Text;
using System.Text.Json;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Tools;

internal sealed class SkillSummarizerClient(HttpClient client) : ISkillSummarizer
{
    private const string _service = "Skills summarizer";

    public async Task<Result<string, Error>> SummarizeAsync(IReadOnlyList<string> skills, CancellationToken ct)
    {
        using StringContent content = new(JsonSerializer.Serialize(new { skills }), Encoding.UTF8, "application/json");
        Result<string, Error> reply = await ToolHttp.PostAsync(client, _service, new Uri("v1/summarize", UriKind.Relative), content, ct).ConfigureAwait(false);
        return reply.IsSuccess ? Parse(reply.Value) : reply.Error;
    }

    private static Result<string, Error> Parse(string json)
    {
        string? summary = ReadSummary(json);
        return string.IsNullOrWhiteSpace(summary) ? ToolErrors.ServiceFailed(_service, "the service returned no summary.") : summary;
    }

    private static string? ReadSummary(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;
            return root.ValueKind is JsonValueKind.Object && root.TryGetProperty("summary", out JsonElement element) && element.ValueKind is JsonValueKind.String
                ? element.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
