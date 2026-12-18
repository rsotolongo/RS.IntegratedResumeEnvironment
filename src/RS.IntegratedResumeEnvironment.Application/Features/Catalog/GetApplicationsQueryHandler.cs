using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Content;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Application.Features.Catalog;

internal sealed class GetApplicationsQueryHandler(IApplicationCatalog catalog, ICommandScriptSource scripts)
    : IQueryHandler<GetApplicationsQuery, Result<ApplicationsResponse, Error>>
{
    public async Task<Result<ApplicationsResponse, Error>> HandleAsync(GetApplicationsQuery query, CancellationToken ct)
    {
        Result<Sourced<IReadOnlyList<ApplicationEntry>>, Error> entries = await catalog.GetAsync(ct).ConfigureAwait(false);
        if (!entries.IsSuccess)
        {
            return entries.Error;
        }

        Result<IReadOnlyList<ApplicationScript>, Error> loadedScripts = await scripts.GetAsync(ct).ConfigureAwait(false);
        if (!loadedScripts.IsSuccess)
        {
            return loadedScripts.Error;
        }

        List<OpenableApplication> applications = [];
        foreach (ApplicationScript script in loadedScripts.Value.Where(static candidate => candidate.Commands.Count > 0))
        {
            ApplicationEntry? entry = entries.Value.Value.FirstOrDefault(candidate => string.Equals(candidate.Name, script.Application, StringComparison.Ordinal));
            if (entry is not null)
            {
                applications.Add(new OpenableApplication(entry, script));
            }
        }

        return new ApplicationsResponse(applications, entries.Value.Origin);
    }
}
