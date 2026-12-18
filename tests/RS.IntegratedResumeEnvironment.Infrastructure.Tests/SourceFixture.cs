using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RS.IntegratedResumeEnvironment.Infrastructure.Local;
using RS.IntegratedResumeEnvironment.Infrastructure.Options;
using RS.IntegratedResumeEnvironment.Infrastructure.Sources;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Tests;

internal static class SourceFixture
{
    public static string DataDirectory { get; } = Path.Combine(AppContext.BaseDirectory, "data");

    public static HttpClient Client(HttpMessageHandler handler)
    {
        return new HttpClient(handler) { BaseAddress = new Uri("https://api.test/") };
    }

    public static LocalDataReader Reader(string directory)
    {
        return new LocalDataReader(Microsoft.Extensions.Options.Options.Create(new DataOptions { Directory = directory }));
    }

    public static LiveThenLocalLoader Loader()
    {
        return new LiveThenLocalLoader(NullLogger<LiveThenLocalLoader>.Instance);
    }

    public static ProfileSource Profile(HttpMessageHandler handler, string? directory = null)
    {
        return new ProfileSource(Client(handler), Reader(directory ?? DataDirectory), Loader(), Microsoft.Extensions.Options.Options.Create(new ApiOptions { ProfileSlug = "rsotolongo" }));
    }

    public static ApplicationCatalog Catalog(HttpMessageHandler handler)
    {
        return new ApplicationCatalog(Client(handler), Reader(DataDirectory), Loader());
    }

    public static RepositorySource Repositories(HttpMessageHandler handler)
    {
        return new RepositorySource(Client(handler), Reader(DataDirectory), Loader(), Microsoft.Extensions.Options.Options.Create(new ApiOptions { ProfileSlug = "rsotolongo" }));
    }

    public static LocalCommandScriptSource Scripts()
    {
        return new LocalCommandScriptSource(Reader(DataDirectory), NullLogger<LocalCommandScriptSource>.Instance);
    }
}
