using FluentValidation;

namespace RS.IntegratedResumeEnvironment.Application.Features.Terminal;

internal sealed class ExecuteTerminalCommandCommandValidator : AbstractValidator<ExecuteTerminalCommandCommand>
{
    public ExecuteTerminalCommandCommandValidator()
    {
        RuleFor(static command => command.Script).NotNull().WithErrorCode("Terminal.ScriptRequired");
        RuleFor(static command => command.Input).NotEmpty().WithErrorCode("Terminal.InputRequired");
    }
}
