using Android.App;
using Android.Content.PM;

namespace RS.IntegratedResumeEnvironment.Android;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    Label = "RS IRE",
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout
        | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
internal sealed class MainActivity : MauiAppCompatActivity;
