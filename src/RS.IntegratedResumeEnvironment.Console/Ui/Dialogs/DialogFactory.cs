using System.Collections.ObjectModel;
using RS.IntegratedResumeEnvironment.Application.Rendering;
using RS.IntegratedResumeEnvironment.Console.Ui.Styling;
using RS.IntegratedResumeEnvironment.Console.Ui.Views;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Console.Ui.Dialogs;

internal static class DialogFactory
{
    private const int _messagePadding = 3;

    public static Task ShowTextAsync(IApplication app, string title, IReadOnlyList<StyledLine> lines, string contentScheme, IReadOnlyList<DialogAction> actions, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(app);
        BorlandDialog dialog = new(title, Dim.Percent(80), Dim.Percent(80));
        ScrollTextView text = new() { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill(3), SchemeName = contentScheme, Lines = lines };
        dialog.Panel.Body.Add(text);
        dialog.Panel.AttachScroll(text);
        foreach (DialogAction action in actions)
        {
            dialog.AddButton(CreateButton(action.Label, action.Run, dialog, action.CloseAfter, isDefault: false), isDefault: false);
        }

        dialog.AddButton(CreateButton("_Close", static () => { }, dialog, closeAfter: true, isDefault: true), isDefault: true);
        return RunAndDisposeAsync(app, dialog, ct);
    }

    public static Task<int?> PickAsync(IApplication app, string title, IReadOnlyList<string> items, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(app);
        return PickCoreAsync(app, title, items, ct);
    }

    public static void ShowMessage(IApplication app, string title, string message)
    {
        ArgumentNullException.ThrowIfNull(app);
        string[] lines = message.Split('\n');
        int textWidth = Math.Max(lines.Max(static line => line.Length), 24);
        int contentWidth = textWidth + (2 * _messagePadding);
        BorlandDialog dialog = new(title, BorlandDialog.OuterWidth(contentWidth), BorlandDialog.OuterHeight(lines.Length + 5));
        dialog.Panel.Body.Add(new Label { X = _messagePadding - 1, Y = 1, Width = textWidth, Height = lines.Length, Text = message });
        dialog.AddButton(CreateButton("O_K", static () => { }, dialog, closeAfter: true, isDefault: true), isDefault: true);
        _ = RunAndDisposeAsync(app, dialog, CancellationToken.None);
    }

    private static async Task<int?> PickCoreAsync(IApplication app, string title, IReadOnlyList<string> items, CancellationToken ct)
    {
        BorlandDialog dialog = new(title, Dim.Percent(50), Dim.Percent(60));
        ScrollListView list = new() { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill(3), SchemeName = BorlandSchemes.List };
        await list.SetSourceAsync(new ObservableCollection<string>(items)).ConfigureAwait(true);
        list.SelectedItem = 0;
        int? chosen = null;
        int? current = 0;
        list.ValueChanged += (_, args) => current = args.NewValue;
        list.Accepted += (_, _) =>
        {
            chosen = current;
            dialog.RequestStop();
        };
        dialog.Panel.Body.Add(list);
        dialog.Panel.AttachScroll(list);
        dialog.AddButton(CreateButton("_Open", () => chosen = current, dialog, closeAfter: true, isDefault: true), isDefault: true);
        dialog.AddButton(CreateButton("_Cancel", static () => { }, dialog, closeAfter: true, isDefault: false), isDefault: false);
        dialog.Initialized += (_, _) => list.SetFocus();
        await RunAndDisposeAsync(app, dialog, ct).ConfigureAwait(false);
        return chosen;
    }

    private static async Task RunAndDisposeAsync(IApplication app, BorlandDialog dialog, CancellationToken ct)
    {
        try
        {
            await app.RunAsync(dialog, ct).ConfigureAwait(false);
        }
        finally
        {
            dialog.Dispose();
        }
    }

    private static Button CreateButton(string label, Action run, BorlandDialog dialog, bool closeAfter, bool isDefault)
    {
        Button button = new()
        {
            Text = label,
            IsDefault = isDefault,
            NoDecorations = true,
            NoPadding = true,
            SchemeName = BorlandSchemes.Button,
            ShadowStyle = ShadowStyles.Opaque,
        };
        button.Accepting += (_, args) =>
        {
            run();
            args.Handled = true;
            if (!closeAfter)
            {
                return;
            }

            dialog.RequestStop();
        };
        return button;
    }
}
