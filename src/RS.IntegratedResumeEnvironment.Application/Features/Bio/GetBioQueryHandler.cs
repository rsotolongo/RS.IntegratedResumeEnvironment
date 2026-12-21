using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Bio;

internal sealed class GetBioQueryHandler(IProfileSource profiles) : IQueryHandler<GetBioQuery, Result<Sourced<BioDocument>, Error>>
{
    public async Task<Result<Sourced<BioDocument>, Error>> HandleAsync(GetBioQuery query, CancellationToken ct)
    {
        Result<Sourced<Profile>, Error> profile = await profiles.GetAsync(query.Locale, ct).ConfigureAwait(false);
        if (!profile.IsSuccess)
        {
            return profile.Error;
        }

        BioDocument document = new BioBuilder(profile.Value.Value, BioLabels.For(query.Locale), query.Kind, forDialog: true).Build();
        return new Sourced<BioDocument>(document, profile.Value.Origin);
    }
}
