using Android.Content;
using Android.Views;
using Android.Widget;

namespace RS.IntegratedResumeEnvironment.Android;

// Keeps the screen clear of the camera cut-out; the system bars are hidden.
internal sealed class SafeAreaLayout(Context context) : LinearLayout(context)
{
    public override WindowInsets? OnApplyWindowInsets(WindowInsets? insets)
    {
        if (insets is not null && OperatingSystem.IsAndroidVersionAtLeast(28))
        {
            DisplayCutout? cutout = insets.DisplayCutout;
            SetPadding(cutout?.SafeInsetLeft ?? 0, cutout?.SafeInsetTop ?? 0, cutout?.SafeInsetRight ?? 0, cutout?.SafeInsetBottom ?? 0);
        }

        return base.OnApplyWindowInsets(insets);
    }
}
