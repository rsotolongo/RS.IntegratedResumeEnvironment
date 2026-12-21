using FluentValidation;

namespace RS.IntegratedResumeEnvironment.Application.Features.DevTools;

internal sealed class SummarizeSkillsQueryValidator : AbstractValidator<SummarizeSkillsQuery>
{
    public SummarizeSkillsQueryValidator()
    {
        RuleFor(static query => query.Skills).NotEmpty().WithErrorCode("DevTools.SkillsRequired");
    }
}
