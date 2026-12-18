using System.Collections.ObjectModel;
using RS.IntegratedResumeEnvironment.Application.Ui.Styling;
using RS.IntegratedResumeEnvironment.Application.Ui.Views;
using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Dialogs;

internal static class DialogFactory
{
    public static Task ShowTextAsync(IApplication app, string title, IReadOnlyList<StyledLine> lines, string contentScheme, IReadOnlyList<DialogAction> actions, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNull(app);
        Dialog dialog = new() { Title = title, Width = Dim.Percent(80), Height = Dim.Percent(80), SchemeName = BorlandSchemes.Chrome };
        dialog.Add(new ScrollTextView { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill(1), SchemeName = contentScheme, Lines = lines });
        foreach (DialogAction action in actions)
        {
            dialog.AddButton(CreateButton(action.Label, action.Run, dialog, closeAfter: false, isDefault: false));
        }

        dialog.AddButton(CreateButton("_Close", static () => { }, dialog, closeAfter: true, isDefault: true));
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
        MessageBox.Query(app, title, message, "_Ok");
    }

    private static async Task<int?> PickCoreAsync(IApplication app, string title, IReadOnlyList<string> items, CancellationToken ct)
    {
        Dialog dialog = new() { Title = title, Width = Dim.Percent(50), Height = Dim.Percent(60), SchemeName = BorlandSchemes.Chrome };
        ListView list = new() { X = 0, Y = 0, Width = Dim.Fill(), Height = Dim.Fill(1) };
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
        dialog.Add(list);
        dialog.AddButton(CreateButton("_Cancel", static () => { }, dialog, closeAfter: true, isDefault: false));
        dialog.AddButton(CreateButton("_Open", () => chosen = current, dialog, closeAfter: true, isDefault: true));
        await RunAndDisposeAsync(app, dialog, ct).ConfigureAwait(false);
        return chosen;
    }

    private static async Task RunAndDisposeAsync(IApplication app, Dialog dialog, CancellationToken ct)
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

    private static Button CreateButton(string label, Action run, Dialog dialog, bool closeAfter, bool isDefault)
    {
        Button button = new() { Text = label, IsDefault = isDefault };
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
