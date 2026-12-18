using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Profiles;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Features.Bio;

internal sealed class GetBusinessCardQueryHandler(IProfileSource profiles) : IQueryHandler<GetBusinessCardQuery, Result<Sourced<BusinessCard>, Error>>
{
    public async Task<Result<Sourced<BusinessCard>, Error>> HandleAsync(GetBusinessCardQuery query, CancellationToken ct)
    {
        Result<Sourced<Profile>, Error> loaded = await profiles.GetAsync(query.Locale, ct).ConfigureAwait(false);
        if (!loaded.IsSuccess)
        {
            return loaded.Error;
        }

        Profile profile = loaded.Value.Value;
        BusinessCard card = new(profile.FullName, profile.Headline, profile.Contact.Phone, profile.Contact.Email, profile.Contact.WebsiteUrl?.ToString());
        return new Sourced<BusinessCard>(card, loaded.Value.Origin);
    }
}
