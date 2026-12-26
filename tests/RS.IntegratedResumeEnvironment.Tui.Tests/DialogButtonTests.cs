using FluentAssertions;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Tui.Dialogs;
using RS.IntegratedResumeEnvironment.Tui.Styling;
using Xunit;

namespace RS.IntegratedResumeEnvironment.Tui.Tests;

/// <summary>
/// Tests of the button row of a dialog on a virtual screen.
/// </summary>
[Collection("Terminal")]
public sealed class DialogButtonTests
{
    /// <summary>
    /// The bio dialog has seven buttons; on an 80 column screen, or a phone, every one must stay on screen.
    /// </summary>
    /// <returns>The task.</returns>
    [Fact]
    public async Task ManyButtonsStayOnANarrowScreenAsync()
    {
        string[] labels = ["PDF", "DOCX", "JSON", "MD", "XML", "Spanish"];
        DialogAction[] actions = [.. labels.Select(static label => new DialogAction("_" + label, static () => { }))];

        Terminal.Gui.Drawing.Cell[][] cells = await VirtualScreen.CaptureAsync(
            app => _ = DialogFactory.ShowTextAsync(app, "Full Bio", [StyledLine.Plain("text")], BorlandSchemes.Desktop, actions, CancellationToken.None),
            dark: true).ConfigureAwait(true);

        foreach (string label in labels.Append("Close"))
        {
            VirtualScreen.Find(cells, label).Column.Should().BeGreaterThanOrEqualTo(0);
        }
    }
}
