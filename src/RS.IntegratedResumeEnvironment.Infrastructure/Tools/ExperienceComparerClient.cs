using System.Text;
using System.Text.Json;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Tools;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Tools;

internal sealed class ExperienceComparerClient(HttpClient client) : IExperienceComparer
{
    private const string _service = "Experience comparer";

    public async Task<Result<ExperienceMatch, Error>> CompareAsync(string jobDescription, CancellationToken ct)
    {
        using StringContent content = new(JsonSerializer.Serialize(new { text = jobDescription }), Encoding.UTF8, "application/json");
        Result<string, Error> reply = await ToolHttp.PostAsync(client, _service, new Uri("v1/compare", UriKind.Relative), content, ct).ConfigureAwait(false);
        return reply.IsSuccess ? Parse(reply.Value) : reply.Error;
    }

    private static Result<ExperienceMatch, Error> Parse(string json)
    {
        ExperienceMatch? match = ReadDocument(json);
        return match is { } found ? found : ToolErrors.ServiceFailed(_service, "the service returned an invalid match.");
    }

    private static ExperienceMatch? ReadDocument(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            return ReadMatch(document.RootElement);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static ExperienceMatch? ReadMatch(JsonElement root)
    {
        if (root.ValueKind is not JsonValueKind.Object || !root.TryGetProperty("score", out JsonElement score) || !score.TryGetDouble(out double similarity))
        {
            return null;
        }

        bool matched = root.TryGetProperty("experience", out JsonElement experience) && experience.ValueKind is not JsonValueKind.Null;
        return matched ? ReadExperience(experience, similarity) : new ExperienceMatch(CompanyName: null, similarity, []);
    }

    private static ExperienceMatch? ReadExperience(JsonElement experience, double similarity)
    {
        string? company = ReadString(experience, "companyName");
        List<string>? highlights = ReadStrings(experience, "highlights");
        return string.IsNullOrWhiteSpace(company) || highlights is null ? null : new ExperienceMatch(company, similarity, highlights);
    }

    private static string? ReadString(JsonElement parent, string name)
    {
        return parent.ValueKind is JsonValueKind.Object && parent.TryGetProperty(name, out JsonElement value) && value.ValueKind is JsonValueKind.String ? value.GetString() : null;
    }

    private static List<string>? ReadStrings(JsonElement parent, string name)
    {
        if (parent.ValueKind is not JsonValueKind.Object || !parent.TryGetProperty(name, out JsonElement value) || value.ValueKind is not JsonValueKind.Array)
        {
            return null;
        }

        List<string> items = [.. value.EnumerateArray().Where(static item => item.ValueKind is JsonValueKind.String).Select(static item => item.GetString()!)];
        return items.Count == value.GetArrayLength() ? items : null;
    }
}
