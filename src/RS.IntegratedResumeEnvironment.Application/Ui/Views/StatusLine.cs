using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;

namespace RS.IntegratedResumeEnvironment.Application.Ui.Views;

internal sealed class StatusLine : View
{
    private const string _separator = " │ ";
    private const int _margin = 1;

    private readonly IReadOnlyList<StatusKey> _keys;

    public StatusLine(IReadOnlyList<StatusKey> keys)
    {
        ArgumentNullException.ThrowIfNull(keys);
        _keys = keys;
        X = 0;
        Y = Pos.AnchorEnd(1);
        Width = Dim.Fill();
        Height = 1;
    }

    public string? Hint { get; private set; }

    public string Origin { get; private set; } = string.Empty;

    public void SetHint(string? hint)
    {
        Hint = hint;
        SetNeedsDraw();
    }

    public void SetOrigin(string origin)
    {
        Origin = origin;
        SetNeedsDraw();
    }

    public bool Handle(Key key)
    {
        ArgumentNullException.ThrowIfNull(key);
        StatusKey? match = _keys.FirstOrDefault(item => item.Key == key);
        match?.Run();
        return match is not null;
    }

    protected override bool OnDrawingContent(DrawContext? context)
    {
        SetAttributeForRole(VisualRole.Normal);
        Move(0, 0);
        AddStr(new string(' ', Viewport.Width));
        Move(_margin, 0);
        if (Hint is null)
        {
            DrawKeys(_keys);
            DrawOrigin();
            return true;
        }

        DrawKeys([_keys[0]]);
        SetAttributeForRole(VisualRole.Normal);
        AddStr(_separator + Hint);
        return true;
    }

    protected override bool OnMouseEvent(Mouse mouse)
    {
        ArgumentNullException.ThrowIfNull(mouse);
        if (!mouse.Flags.HasFlag(MouseFlags.LeftButtonClicked) || mouse.Position is not { } position)
        {
            return base.OnMouseEvent(mouse);
        }

        int start = _margin;
        foreach (StatusKey item in _keys)
        {
            int end = start + item.Width;
            if (position.X >= start && position.X < end)
            {
                item.Run();
                return true;
            }

            start = end + 2;
        }

        return base.OnMouseEvent(mouse);
    }

    private void DrawKeys(IReadOnlyList<StatusKey> keys)
    {
        foreach (StatusKey item in keys)
        {
            SetAttributeForRole(VisualRole.HotNormal);
            AddStr(item.Label);
            SetAttributeForRole(VisualRole.Normal);
            AddStr(" " + item.Text + "  ");
        }
    }

    private void DrawOrigin()
    {
        int x = Viewport.Width - Origin.Length - 1;
        if (x < 0)
        {
            return;
        }

        SetAttributeForRole(VisualRole.Normal);
        Move(x, 0);
        AddStr(Origin);
    }
}
