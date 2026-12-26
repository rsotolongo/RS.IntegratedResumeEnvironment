using Android.Content;
using Android.Graphics;
using Android.Text;
using Android.Util;
using Android.Views;
using Android.Views.InputMethods;
using RS.IntegratedResumeEnvironment.Tui.Hosting;

namespace RS.IntegratedResumeEnvironment.Android;

// The console screen: draws its cells and turns touches and keys into the terminal's.
internal sealed class ScreenView : global::Android.Views.View
{
    private const float _textSp = 14;
    private const string _frameCharacters = "─│═║┌┐└┘├┤╔╗╚╝▓▒░█▀▄▂";

    private readonly TerminalSession _session;
    private readonly CellPainter _painter;
    private readonly ScreenGestures _gestures;
    private readonly GestureDetector _detector;
    private GridMetrics _metrics;
    private int _keyboardHeight;
    private bool _asked;

    public ScreenView(Context context, TerminalSession session)
        : base(context)
    {
        _session = session;
        _painter = new CellPainter(Typeface.CreateFromAsset(context.Assets, "fonts/DepartureMono-Regular.otf")!);
        _gestures = new ScreenGestures(session.Terminal, CellAt, () => _metrics.CellHeight);
        _detector = new GestureDetector(context, _gestures);
        Focusable = true;
        FocusableInTouchMode = true;
        ImportantForAccessibility = ImportantForAccessibility.Yes;
    }

    private float PictureTop => Math.Max(0, (Height - (_metrics.Rows * _metrics.CellHeight)) / 2f);

    // While the on-screen keyboard is open the picture moves up, so that the focused field stays visible.
    private float Shift => _keyboardHeight > 0 && _session.Terminal.Frame?.FieldBottom is { } bottom
        ? Math.Max(0, PictureTop + (bottom * _metrics.CellHeight) - (Height - _keyboardHeight))
        : 0;

    // Asking for input with a hardware keyboard brings up the IME's toolbar, which covers part of the screen.
    private bool TakesScreenTyping => _asked
        || Resources!.Configuration!.Keyboard is global::Android.Content.Res.KeyboardType.Nokeys
        || Resources.Configuration.HardKeyboardHidden is not global::Android.Content.Res.HardKeyboardHidden.No;

    private InputMethodManager? Keyboard => Context!.GetSystemService(Context.InputMethodService) as InputMethodManager;

    public void ShowFrame()
    {
        Invalidate();
        string spoken = Spoken();
        if (string.Equals(ContentDescription, spoken, StringComparison.Ordinal))
        {
            return;
        }

        ContentDescription = spoken;
    }

    // The Kbd key: the on-screen keyboard is wanted even with a hardware one attached.
    public void AskForKeyboard()
    {
        _asked = true;
        Keyboard?.RestartInput(this);
    }

    public void ShowKeyboard()
    {
        RequestFocus();
        if (!TakesScreenTyping)
        {
            return;
        }

        Keyboard?.ShowSoftInput(this, ShowFlags.Implicit);
    }

    public override bool OnCheckIsTextEditor()
    {
        return TakesScreenTyping;
    }

    public override IInputConnection? OnCreateInputConnection(EditorInfo? outAttrs)
    {
        if (!TakesScreenTyping || outAttrs is null)
        {
            return null;
        }

        outAttrs.InputType = InputTypes.ClassText | InputTypes.TextVariationVisiblePassword | InputTypes.TextFlagNoSuggestions;
        outAttrs.ImeOptions = ImeFlags.NoExtractUi | ImeFlags.NoFullscreen;
        return new TypingConnection(this, _session.Terminal);
    }

    public override bool OnKeyDown(Keycode keyCode, KeyEvent? e)
    {
        return (e is not null && HardwareKeys.Send(_session.Terminal, keyCode, e)) || base.OnKeyDown(keyCode, e);
    }

    public override bool OnTouchEvent(MotionEvent? e)
    {
        if (e is null)
        {
            return false;
        }

        _gestures.Follow(e);
        _detector.OnTouchEvent(e);
        return true;
    }

    public override WindowInsets? OnApplyWindowInsets(WindowInsets? insets)
    {
        if (insets is not null && OperatingSystem.IsAndroidVersionAtLeast(30))
        {
            int height = insets.GetInsets(WindowInsets.Type.Ime()).Bottom;
            _asked = _asked && (height > 0 || _keyboardHeight is 0);
            _keyboardHeight = height;
            Invalidate();
        }

        return base.OnApplyWindowInsets(insets);
    }

    protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
    {
        base.OnSizeChanged(w, h, oldw, oldh);
        if (w <= h)
        {
            return;
        }

        _metrics = GridMetrics.Fit(w, h, TypedValue.ApplyDimension(ComplexUnitType.Sp, _textSp, Resources!.DisplayMetrics));
        _painter.Use(_metrics);
        _ = StartAsync(_metrics.Columns, _metrics.Rows);
    }

    protected override void OnDraw(Canvas canvas)
    {
        canvas.DrawColor(Color.Black);
        if (_session.Terminal.Frame is not { } frame)
        {
            return;
        }

        float top = PictureTop - Shift;
        for (int index = 0; index < frame.Cells.Count; index++)
        {
            ScreenCell cell = frame.Cells[index];
            _painter.Draw(canvas, cell.Text, cell.Foreground, cell.Background, (index % frame.Columns) * _metrics.CellWidth, top + ((index / frame.Columns) * _metrics.CellHeight));
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _painter.Dispose();
            _detector.Dispose();
            _gestures.Dispose();
        }

        base.Dispose(disposing);
    }

    private (int Column, int Row) CellAt(float x, float y)
    {
        return (Convert.ToInt32(Math.Floor(x / _metrics.CellWidth)), Convert.ToInt32(Math.Floor((y - PictureTop + Shift) / _metrics.CellHeight)));
    }

    // The text of the screen without its frames, for TalkBack.
    private string Spoken()
    {
        if (_session.Terminal.Frame is not { } frame)
        {
            return string.Empty;
        }

        IEnumerable<string> rows = Enumerable.Range(0, frame.Rows)
            .Select(row => string.Concat(frame.Cells.Skip(row * frame.Columns).Take(frame.Columns)
                .Select(static cell => cell.Text.Length is 1 && _frameCharacters.Contains(cell.Text[0], StringComparison.Ordinal) ? " " : cell.Text)).Trim())
            .Where(static line => line.Length > 0);
        return string.Join('\n', rows);
    }

    private async Task StartAsync(int columns, int rows)
    {
        try
        {
            await _session.ShowOnAsync(columns, rows).ConfigureAwait(true);
        }
        catch (IOException error)
        {
            Startup.Explain(Context!, error.Message);
        }
    }
}
