using System.Text.Json;
using Microsoft.Extensions.Options;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Repositories;
using RS.IntegratedResumeEnvironment.Infrastructure.Options;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Local;

internal sealed class LocalDataReader(IOptions<DataOptions> options)
{
    public async Task<JsonDocument> ReadDocumentAsync(string fileName, CancellationToken ct)
    {
        FileStream stream = File.OpenRead(PathOf(fileName));
        await using (stream.ConfigureAwait(false))
        {
            return await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);
        }
    }

    public async Task<Profile> ReadProfileAsync(string fileName, CancellationToken ct)
    {
        FileStream stream = File.OpenRead(PathOf(fileName));
        await using (stream.ConfigureAwait(false))
        {
            Profile? profile = await JsonSerializer.DeserializeAsync<Profile>(stream, JsonDefaults.Options, ct).ConfigureAwait(false);
            return profile ?? throw new JsonException($"'{fileName}' is empty.");
        }
    }

    public async Task<List<RepositoryLink>> ReadRepositoriesAsync(string fileName, CancellationToken ct)
    {
        FileStream stream = File.OpenRead(PathOf(fileName));
        await using (stream.ConfigureAwait(false))
        {
            List<RepositoryLink>? links = await JsonSerializer.DeserializeAsync<List<RepositoryLink>>(stream, JsonDefaults.Options, ct).ConfigureAwait(false);
            return links ?? throw new JsonException($"'{fileName}' is empty.");
        }
    }

    private string PathOf(string fileName)
    {
        string directory = options.Value.Directory;
        return Path.Combine(Path.IsPathRooted(directory) ? directory : Path.Combine(AppContext.BaseDirectory, directory), fileName);
    }
}
