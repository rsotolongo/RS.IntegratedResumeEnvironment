using System.Runtime.CompilerServices;
using FluentAssertions;
using RS.IntegratedResumeEnvironment.Tui.Hosting;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Tui.Tests;

/// <summary>
/// Tests of the console's screens run for a host. They fail if Terminal.Gui no longer accepts the hosted screen.
/// </summary>
[Collection("Terminal")]
public sealed class HostedTerminalTests
{
    /// <summary>
    /// The program draws itself on the hosted screen.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task StartDrawsMenuAndStatusLineAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        session.Screen.Should().Contain("File").And.Contain("F3 Open");
        session.Terminal.Frame!.Columns.Should().Be(100);
        session.Terminal.Frame.Rows.Should().Be(30);
    }

    /// <summary>
    /// A tap is a click.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task TapOnTheStatusLineOpensTheFolderPickerAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        session.Tap("F3 Open");

        await session.WaitForAsync("Open Folder ═").ConfigureAwait(true);
        session.Screen.Should().Contain("Open Folder");
    }

    /// <summary>
    /// Typed text reaches the command line and runs.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task TypingACommandRunsItAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        await session.OpenFolderAsync("Business Card").ConfigureAwait(true);

        session.Terminal.Type("help\n");

        await session.WaitForAsync("> help").ConfigureAwait(true);
        session.Screen.Should().Contain("> help");
    }

    /// <summary>
    /// Touching the terminal panel asks for the keyboard and reports where the command line is.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task TapInTheTerminalAsksForTheKeyboardAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        await session.OpenFolderAsync("Business Card").ConfigureAwait(true);
        (int column, int row) = session.Find("type 'help'");

        session.Terminal.Tap(column, row + 2);

        await session.WaitForAsync(() => session.KeyboardRequests > 0, "a keyboard request").ConfigureAwait(true);
        session.Terminal.Type("x");
        await session.WaitForAsync("> x").ConfigureAwait(true);
        session.Terminal.Frame!.FieldBottom.Should().Be(session.Find("> x").Row + 1);
    }

    /// <summary>
    /// Going back closes a dialog; with none open there is nothing to close.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task CanGoBackOnlyWithAnOverlayAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        session.Terminal.Frame!.CanGoBack.Should().BeFalse();

        session.Terminal.Press(TerminalKey.F1);
        await session.WaitForAsync("About ═").ConfigureAwait(true);
        session.Terminal.Frame.CanGoBack.Should().BeTrue();

        session.Terminal.Press(TerminalKey.Escape);
        await session.WaitForAsync(() => !session.Terminal.Frame.CanGoBack, "the dialog to close").ConfigureAwait(true);
    }

    /// <summary>
    /// The exit key ends the program and tells the host.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ExitKeyEndsTheProgramAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        session.Terminal.Type("x", KeyModifiers.Alt);

        await session.WaitForAsync(() => session.Ended, "the program to end").ConfigureAwait(true);
        session.Ended.Should().BeTrue();
    }

    /// <summary>
    /// Touches outside the screen, or before there is one, do nothing.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task TouchOutsideTheGridIsIgnoredAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        session.Terminal.Tap(-5, 500);
        session.Terminal.Scroll(1000, -1, 3);
        session.Terminal.Select(400, 400, SelectPhase.Start);
        session.Terminal.Select(400, 400, SelectPhase.End);

        session.Terminal.Press(TerminalKey.F1);
        await session.WaitForAsync("About ═").ConfigureAwait(true);
        session.Platform.Links.Should().BeEmpty();
    }

    /// <summary>
    /// Dragging over the output copies the text when the finger is lifted.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task SelectingTextCopiesItToThePlatformAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        await session.OpenFolderAsync("Business Card").ConfigureAwait(true);
        (int column, int row) = session.Find("type 'help'");

        session.Terminal.Select(column, row, SelectPhase.Start);
        session.Terminal.Select(column + 4, row, SelectPhase.Move);
        session.Terminal.Select(column + 4, row, SelectPhase.End);

        await session.WaitForAsync(() => session.Platform.Copies.Count > 0, "copied text").ConfigureAwait(true);
        session.Platform.Copies[0].Should().Be("type");
    }

    /// <summary>
    /// A download goes to the host instead of the "Saved to" message.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task DownloadedFileGoesToThePlatformAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        await session.OpenFolderAsync("Business Card").ConfigureAwait(true);
        session.Terminal.Press(TerminalKey.F9, KeyModifiers.Control);
        await session.WaitForAsync("VCF").ConfigureAwait(true);

        session.Tap("VCF");

        await session.WaitForAsync(() => session.Platform.Files.Count > 0, "a file").ConfigureAwait(true);
        session.Platform.Files[0].Should().EndWith(".vcf");
        session.Screen.Should().NotContain("Saved to");
    }

    /// <summary>
    /// A link in a dialog opens in the browser.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task TappingALinkInADialogOpensItAsync()
    {
        HostedSession session = await HostedSession.StartAsync().ConfigureAwait(true);
        await using ConfiguredAsyncDisposable scope = session.ConfigureAwait(true);
        session.Tap("Help");
        await session.WaitForAsync("Links").ConfigureAwait(true);
        session.Tap("Links");
        await session.WaitForAsync("github.com").ConfigureAwait(true);

        session.Tap("github.com");

        await session.WaitForAsync(() => session.Platform.Links.Count > 0, "a link").ConfigureAwait(true);
        session.Platform.Links[0].Should().Be(new Uri("https://github.com/rsotolongo"));
    }

    /// <summary>
    /// The link is the one under the column, without the punctuation around it.
    /// </summary>
    /// <param name="column">The column touched.</param>
    /// <param name="expected">The link, or empty for none.</param>
    [Theory]
    [InlineData(0, "")]
    [InlineData(4, "https://example.com/a")]
    [InlineData(24, "https://example.com/a")]
    [InlineData(27, "")]
    [InlineData(30, "http://example.org/")]
    public void LinkInLineFindsTheUrlUnderTheColumn(int column, string expected)
    {
        Uri? found = ScreenLinks.InLine("See https://example.com/a, or http://example.org/.", column);

        (found?.AbsoluteUri ?? string.Empty).Should().Be(expected);
    }
}
