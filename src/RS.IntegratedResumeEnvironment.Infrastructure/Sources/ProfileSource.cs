using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Infrastructure.Local;
using RS.IntegratedResumeEnvironment.Infrastructure.Options;

namespace RS.IntegratedResumeEnvironment.Infrastructure.Sources;

internal sealed class ProfileSource(HttpClient client, LocalDataReader reader, LiveThenLocalLoader loader, IOptions<ApiOptions> options) : IProfileSource
{
    public Task<Result<Sourced<Profile>, Error>> GetAsync(Locale locale, CancellationToken ct)
    {
        string code = locale is Locale.Es ? "es" : "en";
        string localFile = $"profileResponse.{code}.json";
        return loader.LoadAsync(
            $"the {code} profile",
            localFile,
            token => LiveAsync(code, token),
            token => reader.ReadProfileAsync(localFile, token),
            ct);
    }

    private async Task<Profile> LiveAsync(string code, CancellationToken ct)
    {
        Uri address = new($"v1/profile/{Uri.EscapeDataString(options.Value.ProfileSlug)}?locale={code}", UriKind.Relative);
        Profile? profile = await client.GetFromJsonAsync<Profile>(address, JsonDefaults.Options, ct).ConfigureAwait(false);
        return profile ?? throw new InvalidOperationException("The profile API returned no content.");
    }
}
