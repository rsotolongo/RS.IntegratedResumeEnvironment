using Android.App;
using Android.Runtime;

namespace RS.IntegratedResumeEnvironment.Android;

[Application]
internal sealed class MainApplication(nint handle, JniHandleOwnership ownership) : MauiApplication(handle, ownership)
{
    protected override MauiApp CreateMauiApp()
    {
        return MauiProgram.CreateMauiApp();
    }
}
