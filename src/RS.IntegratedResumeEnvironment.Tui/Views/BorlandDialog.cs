using System.Drawing;
using RS.IntegratedResumeEnvironment.Tui.Styling;
using Terminal.Gui.Drawing;
using Terminal.Gui.Drivers;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace RS.IntegratedResumeEnvironment.Tui.Views;

internal sealed class BorlandDialog : Dialog
{
    private const int _shadowWidth = 2;
    private const int _shadowHeight = 1;

    private const int _minButtonWidth = 12;
    private const int _buttonGap = 3;

    private readonly List<Button> _buttons = [];
    private Button? _default;

    public BorlandDialog(string title, Dim width, Dim height)
    {
        BorderStyle = LineStyle.None;
        ShadowStyle = ShadowStyles.None;
        SchemeName = BorlandSchemes.Chrome;
        ViewportSettings |= ViewportSettingsFlags.Transparent;
        Width = width;
        Height = height;
        Panel = new BorlandFrame(BorlandSchemes.DialogFrame, BorlandSchemes.Chrome)
        {
            X = 0,
            Y = 0,
            Width = Dim.Fill(_shadowWidth),
            Height = Dim.Fill(_shadowHeight),
        };
        Panel.SetCaption(title);
        Panel.Body.Add(ButtonRow);
        Panel.CloseRequested += (_, _) => RequestStop();
        Add(Panel);
    }

    public BorlandFrame Panel { get; }

    private View ButtonRow { get; } = new() { X = Pos.Center(), Y = Pos.AnchorEnd(2), Width = Dim.Auto(), Height = 2, CanFocus = true, TabStop = TabBehavior.NoStop };

    public static int OuterWidth(int contentWidth)
    {
        return contentWidth + 2 + _shadowWidth;
    }

    public static int OuterHeight(int contentHeight)
    {
        return contentHeight + 2 + _shadowHeight;
    }

    public void AddButton(Button button, bool isDefault)
    {
        ArgumentNullException.ThrowIfNull(button);
        button.Y = 0;
        ButtonRow.Add(button);
        _buttons.Add(button);
        _default = isDefault ? button : _default;
        LayoutButtons();
    }

    public void PaintShadow(IDriver driver)
    {
        ArgumentNullException.ThrowIfNull(driver);
        int width = Viewport.Width;
        int height = Viewport.Height;
        for (int row = _shadowHeight; row < height; row++)
        {
            for (int column = row == height - _shadowHeight ? _shadowWidth : width - _shadowWidth; column < width; column++)
            {
                Shade(driver, ViewportToScreen(new Point(column, row)));
            }
        }
    }

    protected override void OnSubViewLayout(LayoutEventArgs args)
    {
        if (_buttons.Count > 0)
        {
            LayoutButtons();
        }

        base.OnSubViewLayout(args);
    }

    protected override bool OnKeyDown(Key key)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (key == Key.Tab)
        {
            return MoveFocus(1);
        }

        return key == Key.Tab.WithShift ? MoveFocus(-1) : base.OnKeyDown(key);
    }

    protected override bool OnKeyDownNotHandled(Key key)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (key != Key.Enter || _default is null)
        {
            return base.OnKeyDownNotHandled(key);
        }

        _default.InvokeCommand(Command.Accept);
        return true;
    }

    private static void Shade(IDriver driver, Point screen)
    {
        if (driver.Contents is not { } contents || !new Rectangle(0, 0, contents.GetLength(1), contents.GetLength(0)).Contains(screen))
        {
            return;
        }

        string grapheme = contents[screen.Y, screen.X].Grapheme;
        driver.CurrentAttribute = new Terminal.Gui.Drawing.Attribute(in Vga.DarkGray, in Vga.Black);
        driver.Move(screen.X, screen.Y);
        driver.AddStr(string.IsNullOrWhiteSpace(grapheme) ? " " : grapheme);
    }

    private static int LabelWidth(Button button)
    {
        return button.Text.Replace("_", string.Empty, StringComparison.Ordinal).Length;
    }

    // Buttons share one width while they fit; on a narrow screen each takes only what its label needs.
    private void LayoutButtons()
    {
        int shared = Math.Max(_minButtonWidth, _buttons.Max(LabelWidth) + 4);
        int room = Viewport.Width - _shadowWidth - 2;
        bool fits = room <= 0 || (_buttons.Count * (shared + _buttonGap)) - _buttonGap + 1 <= room;
        int x = 0;
        foreach (Button button in _buttons)
        {
            int width = fits ? shared : LabelWidth(button) + 2;
            button.Width = width;
            button.X = x;
            x += width + (fits ? _buttonGap : 1);
        }

        ButtonRow.Width = x - (fits ? _buttonGap : 1) + 1;
    }

    private bool MoveFocus(int step)
    {
        List<View> order = [.. Panel.Body.SubViews.Where(view => view != ButtonRow && view.CanFocus), .. _buttons];
        int current = order.FindIndex(static view => view.HasFocus);
        order[(Math.Max(current, 0) + step + order.Count) % order.Count].SetFocus();
        return true;
    }
}
