using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;
using Android.Widget;

namespace RS.IntegratedResumeEnvironment.Android;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    Label = "RS IRE",
    ScreenOrientation = ScreenOrientation.SensorLandscape,
    WindowSoftInputMode = SoftInput.AdjustNothing | SoftInput.StateHidden,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout
        | ConfigChanges.SmallestScreenSize | ConfigChanges.Density | ConfigChanges.Keyboard | ConfigChanges.KeyboardHidden)]
internal sealed class MainActivity : Activity
{
    private const int _sideKeysDp = 112;

    private TerminalSession? _session;
    private ScreenView? _screen;

    private MainApplication Host => Application as MainApplication ?? throw new InvalidOperationException("The app's services are missing.");

    public override void OnWindowFocusChanged(bool hasFocus)
    {
        base.OnWindowFocusChanged(hasFocus);
        if (!hasFocus || Window?.DecorView is not { } decor)
        {
            return;
        }

        HideSystemBars(decor);
    }

    public override void OnBackPressed()
    {
        if (_session?.Terminal.Frame?.CanGoBack is true)
        {
            _session.Terminal.Press(Tui.Hosting.TerminalKey.Escape);
            return;
        }

        MoveTaskToBack(nonRoot: true);
    }

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        SetTheme(global::Android.Resource.Style.ThemeMaterialNoActionBarFullscreen);
        base.OnCreate(savedInstanceState);
        Platform.Init(this, savedInstanceState);
        _session = Host.Session;
        _screen = new ScreenView(this, _session);
        SetContentView(Layout(_screen, new SideKeys(this, _session.Terminal, _screen.AskForKeyboard)));
        _session.Terminal.FrameChanged += OnFrameChanged;
        _session.Terminal.KeyboardRequested += OnKeyboardRequested;
        _session.Terminal.Exited += OnExited;
        _session.Terminal.Failed += OnFailed;
        _screen.RequestFocus();
    }

    protected override void OnDestroy()
    {
        if (_session is not null)
        {
            _session.Terminal.FrameChanged -= OnFrameChanged;
            _session.Terminal.KeyboardRequested -= OnKeyboardRequested;
            _session.Terminal.Exited -= OnExited;
            _session.Terminal.Failed -= OnFailed;
        }

        base.OnDestroy();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _screen?.Dispose();
        }

        base.Dispose(disposing);
    }

    private static void HideSystemBars(global::Android.Views.View decor)
    {
        if (!OperatingSystem.IsAndroidVersionAtLeast(30))
        {
            decor.SystemUiFlags = SystemUiFlags.ImmersiveSticky | SystemUiFlags.Fullscreen | SystemUiFlags.HideNavigation;
            return;
        }

        decor.WindowInsetsController?.Hide(WindowInsets.Type.SystemBars());
    }

    private SafeAreaLayout Layout(ScreenView screen, SideKeys keys)
    {
        SafeAreaLayout layout = new(this) { Orientation = Orientation.Horizontal };
        layout.SetBackgroundColor(global::Android.Graphics.Color.Black);
        using LinearLayout.LayoutParams main = new(0, ViewGroup.LayoutParams.MatchParent, 1);
        using LinearLayout.LayoutParams side = new(Convert.ToInt32(_sideKeysDp * Resources!.DisplayMetrics!.Density), ViewGroup.LayoutParams.MatchParent);
        layout.AddView(screen, main);
        layout.AddView(keys, side);
        return layout;
    }

    private void OnFrameChanged(object? sender, EventArgs args)
    {
        RunOnUiThread(() => _screen?.ShowFrame());
    }

    private void OnKeyboardRequested(object? sender, EventArgs args)
    {
        RunOnUiThread(() => _screen?.ShowKeyboard());
    }

    private void OnExited(object? sender, EventArgs args)
    {
        RunOnUiThread(() =>
        {
            FinishAndRemoveTask();
            _ = Host.EndSessionAsync();
        });
    }

    private void OnFailed(object? sender, EventArgs args)
    {
        RunOnUiThread(() => Startup.Explain(this, "The screens stopped unexpectedly. The details are in the app's log."));
    }
}
