using FluentValidation;

namespace RS.IntegratedResumeEnvironment.Application.Features.Content;

internal sealed class GetFileTextQueryValidator : AbstractValidator<GetFileTextQuery>
{
    public GetFileTextQueryValidator()
    {
        RuleFor(static query => query.FileName).NotEmpty().WithErrorCode("Content.FileNameRequired");
        RuleFor(static query => query.Lines).NotNull().WithErrorCode("Content.LinesRequired");
    }
}
