using Android.App;
using Android.Content;

namespace RS.IntegratedResumeEnvironment.Android;

internal static class Startup
{
    public static void Explain(Context context, string reason)
    {
        using AlertDialog.Builder dialog = new(context);
        dialog.SetTitle("The app could not start")
            ?.SetMessage(reason)
            ?.SetPositiveButton("Close", (_, _) => (context as Activity)?.FinishAndRemoveTask())
            ?.Show();
    }
}
