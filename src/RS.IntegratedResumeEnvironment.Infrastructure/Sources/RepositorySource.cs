using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Repositories;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Infrastructure.Local;
using RS.IntegratedResumeEnvironment.Infrastructure.Options;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Sources;

internal sealed class RepositorySource(HttpClient client, LocalDataReader reader, LiveThenLocalLoader loader, IOptions<ApiOptions> options) : IRepositorySource
{
    private const string _localFile = "repositoriesResponse.json";

    public Task<Result<Sourced<IReadOnlyList<RepositoryLink>>, Error>> GetAsync(CancellationToken ct)
    {
        return loader.LoadAsync("the repositories", _localFile, LiveAsync, LocalAsync, ct);
    }

    private async Task<IReadOnlyList<RepositoryLink>> LiveAsync(CancellationToken ct)
    {
        Uri address = new($"v1/repositories/{Uri.EscapeDataString(options.Value.ProfileSlug)}", UriKind.Relative);
        List<RepositoryLink>? links = await client.GetFromJsonAsync<List<RepositoryLink>>(address, JsonDefaults.Options, ct).ConfigureAwait(false);
        return links ?? throw new InvalidOperationException("The repositories API returned no content.");
    }

    private async Task<IReadOnlyList<RepositoryLink>> LocalAsync(CancellationToken ct)
    {
        return await reader.ReadRepositoriesAsync(_localFile, ct).ConfigureAwait(false);
    }
}
