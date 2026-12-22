using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Features.Terminal;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Domain.Common;
using RS.IntegratedResumeEnvironment.Domain.Terminal;

namespace RS.IntegratedResumeEnvironment.Components.State;

internal sealed class TerminalState(ISender sender, TimeProvider time)
{
    private static readonly TimeSpan ReplayDelay = TimeSpan.FromMilliseconds(75);

    private int _replay;

    public event EventHandler? Changed;

    public event EventHandler<ResultRequestedEventArgs>? ResultRequested;

    public IReadOnlyList<StyledLine> Lines { get; private set; } = [];

    public async Task SubmitAsync(ApplicationScript script, string input, CancellationToken ct)
    {
        int replay = ++_replay;
        Result<TerminalExecution, Error> result = await sender.SendAsync(new ExecuteTerminalCommandCommand(script, input), ct).ConfigureAwait(true);
        if (!result.IsSuccess)
        {
            Append(StyledLine.Of("> " + input, SpanStyle.Cyan));
            Append(StyledLine.Of(result.Error.Description, SpanStyle.Red));
        }
        else if (result.Value.Clear)
        {
            Lines = [];
            Changed?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Append(StyledLine.Of("> " + input, SpanStyle.Cyan));
            await ReplayAsync(script, result.Value, replay, ct).ConfigureAwait(true);
        }
    }

    public async Task RunAsync(ApplicationScript script, CancellationToken ct)
    {
        Result<CommandScript, Error> command = await sender.SendAsync(new GetRunCommandQuery(script), ct).ConfigureAwait(true);
        if (!command.IsSuccess)
        {
            Append(StyledLine.Of(command.Error.Description, SpanStyle.Red));
            return;
        }

        await SubmitAsync(script, command.Value.Input, ct).ConfigureAwait(true);
    }

    public void Reset(string? applicationName)
    {
        _replay++;
        Lines = applicationName is null ? [] : [StyledLine.Of($"{applicationName} - type 'help' for the commands", SpanStyle.Dim)];
        Changed?.Invoke(this, EventArgs.Empty);
    }

    // A newer command or another folder ends this replay.
    private async Task ReplayAsync(ApplicationScript script, TerminalExecution execution, int replay, CancellationToken ct)
    {
        for (int index = 0; index < execution.Lines.Count && replay == _replay; index++)
        {
            await Task.Delay(ReplayDelay, time, ct).ConfigureAwait(true);
            if (replay == _replay)
            {
                Append(OutputLineMapper.Map(execution.Lines[index]));
            }
        }

        RequestResult(script, execution.OpensResultScreen && replay == _replay);
    }

    private void RequestResult(ApplicationScript script, bool requested)
    {
        if (!requested)
        {
            return;
        }

        ResultRequested?.Invoke(this, new ResultRequestedEventArgs(script));
    }

    private void Append(StyledLine line)
    {
        Lines = [.. Lines, line];
        Changed?.Invoke(this, EventArgs.Empty);
    }
}
