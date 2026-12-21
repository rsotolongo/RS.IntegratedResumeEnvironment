using System.Text.Json;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Infrastructure.Local;
using RS.IntegratedResumeEnvironment.Infrastructure.Parsing;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Sources;

internal sealed class ApplicationCatalog(HttpClient client, LocalDataReader reader, LiveThenLocalLoader loader) : IApplicationCatalog
{
    private const string _localFile = "contentResponse.json";

    public Task<Result<Sourced<IReadOnlyList<ApplicationEntry>>, Error>> GetAsync(CancellationToken ct)
    {
        return loader.LoadAsync("the application catalog", _localFile, LiveAsync, LocalAsync, ct);
    }

    private async Task<IReadOnlyList<ApplicationEntry>> LiveAsync(CancellationToken ct)
    {
        Stream stream = await client.GetStreamAsync(new Uri("v1/content", UriKind.Relative), ct).ConfigureAwait(false);
        await using (stream.ConfigureAwait(false))
        {
            using JsonDocument document = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
            return ContentTreeParser.Parse(document.RootElement);
        }
    }

    private async Task<IReadOnlyList<ApplicationEntry>> LocalAsync(CancellationToken ct)
    {
        using JsonDocument document = await reader.ReadDocumentAsync(_localFile, ct).ConfigureAwait(false);
        return ContentTreeParser.Parse(document.RootElement);
    }
}
