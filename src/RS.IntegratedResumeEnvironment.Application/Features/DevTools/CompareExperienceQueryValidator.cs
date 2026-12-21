using FluentValidation;

namespace RS.IntegratedResumeEnvironment.Application.Features.DevTools;

internal sealed class CompareExperienceQueryValidator : AbstractValidator<CompareExperienceQuery>
{
    public CompareExperienceQueryValidator()
    {
        RuleFor(static query => query.JobDescription).NotEmpty().WithErrorCode("DevTools.JobDescriptionRequired");
    }
}
