using System.Globalization;
using System.Text;
using FluentAssertions;
using RS.IntegratedResumeEnvironment.Application.Ui.Dialogs;
using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using Terminal.Gui.App;
using Terminal.Gui.Input;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

/// <summary>
/// Tests of the list picker dialog on a virtual screen.
/// </summary>
public sealed class PickDialogTests
{
    /// <summary>
    /// A list longer than the dialog shows a vertical scroll bar; a short one does not.
    /// </summary>
    /// <param name="count">The number of items.</param>
    /// <param name="expected">Whether the scroll bar is drawn.</param>
    /// <returns>The task.</returns>
    [Theory]
    [InlineData(200, true)]
    [InlineData(3, false)]
    public async Task PickShowsScrollBarOnlyWhenItemsOverflowAsync(int count, bool expected)
    {
        (string screen, _) = await RunPickerAsync(Folders(count)).ConfigureAwait(true);

        screen.Contains('▲', StringComparison.Ordinal).Should().Be(expected);
        screen.Contains('▼', StringComparison.Ordinal).Should().Be(expected);
    }

    /// <summary>
    /// Moving the selection past the last visible row scrolls the list to it.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task PickScrollsToFollowTheSelectionAsync()
    {
        string[] items = Folders(60);

        (string screen, _) = await RunPickerAsync(items, [.. Enumerable.Repeat(Key.CursorDown, items.Length)]).ConfigureAwait(true);

        screen.Should().Contain("Folder 60").And.NotContain("Folder 1 ");
    }

    /// <summary>
    /// The scroll bar spans the rows of the list, not the whole dialog.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task PickScrollBarSpansOnlyTheListAsync()
    {
        (string screen, _) = await RunPickerAsync(Folders(60)).ConfigureAwait(true);

        string[] lines = screen.Split('\n');
        lines.Single(static line => line.Contains('▲', StringComparison.Ordinal)).Should().Contain("Folder 1 ");
        lines.Single(static line => line.Contains('▼', StringComparison.Ordinal)).Should().Contain("Folder ");
    }

    /// <summary>
    /// The position marker follows the list when the keyboard scrolls it.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task PickScrollMarkerFollowsTheKeyboardAsync()
    {
        (string screen, _) = await RunPickerAsync(Folders(60), [.. Enumerable.Repeat(Key.CursorDown, 60)]).ConfigureAwait(true);

        List<string> lines = [.. screen.Split('\n')];
        int end = lines.FindIndex(static line => line.Contains('▼', StringComparison.Ordinal));
        lines[end - 1].Should().Contain("■");
    }

    /// <summary>
    /// Enter opens the highlighted item without moving focus first.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task PickReturnsTheHighlightedItemOnEnterAsync()
    {
        (_, int? chosen) = await RunPickerAsync(["One", "Two", "Three"], Key.CursorDown, Key.Enter).ConfigureAwait(true);

        chosen.Should().Be(1);
    }

    private static string[] Folders(int count)
    {
        return [.. Enumerable.Range(1, count).Select(static number => string.Create(CultureInfo.InvariantCulture, $"Folder {number}"))];
    }

    private static async Task<(string Screen, int? Chosen)> RunPickerAsync(IReadOnlyList<string> items, params Key[] keys)
    {
        BorlandSchemes.Register();
        using IApplication app = Terminal.Gui.App.Application.Create();
        app.Init("ansi");
        StringBuilder screen = new();
        int tick = 0;
        app.AddTimeout(
            TimeSpan.FromMilliseconds(200),
            () =>
            {
                // The keys arrive after the first frame and nothing forces a redraw, as in a real session.
                tick++;
                if (tick is 2)
                {
                    foreach (Key key in keys)
                    {
                        app.Keyboard.RaiseKeyDownEvent(key);
                    }
                }

                app.LayoutAndDraw(forceRedraw: false);
                if (tick < 3)
                {
                    return true;
                }

                int column = 0;
                foreach (Terminal.Gui.Drawing.Cell cell in app.Driver!.Contents!)
                {
                    screen.Append(cell.Grapheme);
                    column++;
                    if (column % app.Screen.Width is 0)
                    {
                        screen.Append('\n');
                    }
                }

                app.RequestStop();
                return false;
            });
        int? chosen = await DialogFactory.PickAsync(app, "Open Folder", items, CancellationToken.None).ConfigureAwait(false);
        return (screen.ToString(), chosen);
    }
}
