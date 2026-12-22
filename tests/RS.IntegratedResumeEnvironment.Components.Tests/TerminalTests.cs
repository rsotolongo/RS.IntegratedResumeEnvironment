using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Components.State;
using RS.IntegratedResumeEnvironment.Components.Workspace;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Components.Tests;

/// <summary>
/// Tests of the replaying terminal.
/// </summary>
public sealed class TerminalTests
{
    private static readonly TimeSpan Tick = TimeSpan.FromMilliseconds(75);

    /// <summary>
    /// Output appears one tick after the echoed command.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task SubmitRecordedCommandReplaysAfter75MsAsync()
    {
        FakeTimeProvider time = new();
        BunitContext context = ContextWith(time);
        await using (context.ConfigureAwait(true))
        {
            TerminalState terminal = context.Services.GetRequiredService<TerminalState>();

            Task replay = terminal.SubmitAsync(Fixture.Script, "npm install", CancellationToken.None);

            TextOf(terminal).Should().Equal("> npm install");
            await DrainAsync(replay, time).ConfigureAwait(true);
            TextOf(terminal).Should().Equal("> npm install", "added 1 package");
        }
    }

    /// <summary>
    /// The result screen is requested once all output is shown.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task SubmitResultScreenCommandRequestsResultAfterLastLineAsync()
    {
        FakeTimeProvider time = new();
        BunitContext context = ContextWith(time);
        await using (context.ConfigureAwait(true))
        {
            TerminalState terminal = context.Services.GetRequiredService<TerminalState>();
            List<int> linesWhenRequested = [];
            terminal.ResultRequested += (_, _) => linesWhenRequested.Add(terminal.Lines.Count);

            await DrainAsync(terminal.SubmitAsync(Fixture.Script, "npm run dev", CancellationToken.None), time).ConfigureAwait(true);

            linesWhenRequested.Should().Equal(3);
        }
    }

    /// <summary>
    /// Clear empties the output.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task SubmitClearEmptiesLinesAsync()
    {
        BunitContext context = ContextWith(new FakeTimeProvider());
        await using (context.ConfigureAwait(true))
        {
            TerminalState terminal = context.Services.GetRequiredService<TerminalState>();
            terminal.Reset("Demo app");

            await terminal.SubmitAsync(Fixture.Script, "clear", CancellationToken.None).ConfigureAwait(true);

            terminal.Lines.Should().BeEmpty();
        }
    }

    /// <summary>
    /// An unknown command is reported in red.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task SubmitUnknownShowsRedErrorAsync()
    {
        BunitContext context = ContextWith(new FakeTimeProvider());
        await using (context.ConfigureAwait(true))
        {
            TerminalState terminal = context.Services.GetRequiredService<TerminalState>();

            await terminal.SubmitAsync(Fixture.Script, "rm -rf", CancellationToken.None).ConfigureAwait(true);

            terminal.Lines[^1].Spans[0].Style.Should().Be(SpanStyle.Red);
        }
    }

    /// <summary>
    /// A new command stops the replay in progress.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task SubmitWhileReplayingOnlyNewestWritesAsync()
    {
        FakeTimeProvider time = new();
        BunitContext context = ContextWith(time);
        await using (context.ConfigureAwait(true))
        {
            TerminalState terminal = context.Services.GetRequiredService<TerminalState>();

            Task first = terminal.SubmitAsync(Fixture.Script, "npm run dev", CancellationToken.None);
            Task second = terminal.SubmitAsync(Fixture.Script, "npm install", CancellationToken.None);
            await DrainAsync(Task.WhenAll(first, second), time).ConfigureAwait(true);

            TextOf(terminal).Should().Equal("> npm run dev", "> npm install", "added 1 package");
        }
    }

    /// <summary>
    /// Opening another folder stops the replay in progress.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ResetWhileReplayingStopsOldReplayAsync()
    {
        FakeTimeProvider time = new();
        BunitContext context = ContextWith(time);
        await using (context.ConfigureAwait(true))
        {
            TerminalState terminal = context.Services.GetRequiredService<TerminalState>();

            Task replay = terminal.SubmitAsync(Fixture.Script, "npm run dev", CancellationToken.None);
            terminal.Reset("Other");
            await DrainAsync(replay, time).ConfigureAwait(true);

            TextOf(terminal).Should().Equal("Other - type 'help' for the commands");
        }
    }

    /// <summary>
    /// Every recorded command has a button, so nothing needs typing.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task TerminalViewShowsButtonPerCommandPlusHelpAndClearAsync()
    {
        BunitContext context = ContextWith(new FakeTimeProvider());
        await using (context.ConfigureAwait(true))
        {
            WorkspaceState workspace = context.Services.GetRequiredService<WorkspaceState>();
            workspace.Open(new(Fixture.Entry, Fixture.Script));

            IRenderedComponent<TerminalView> view = context.Render<TerminalView>();

            view.FindAll(".commands button").Select(static button => button.TextContent).Should().Equal("npm install", "npm run dev", "help", "clear");
        }
    }

    private static BunitContext ContextWith(FakeTimeProvider time)
    {
        return Fixture.Create(configure: services => services.AddSingleton<TimeProvider>(time));
    }

    private static IEnumerable<string> TextOf(TerminalState terminal)
    {
        return terminal.Lines.Select(static line => string.Concat(line.Spans.Select(static span => span.Text)));
    }

    private static async Task DrainAsync(Task replay, FakeTimeProvider time)
    {
        for (int tick = 0; tick < 20 && !replay.IsCompleted; tick++)
        {
            time.Advance(Tick);
            await Task.Yield();
        }

        await replay.WaitAsync(TimeSpan.FromSeconds(5), TimeProvider.System, CancellationToken.None).ConfigureAwait(true);
    }
}
