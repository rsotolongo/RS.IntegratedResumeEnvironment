using RS.IntegratedResumeEnvironment.Components.Platform;

namespace RS.IntegratedResumeEnvironment.Android;

internal sealed class App(BackNavigation navigation) : Microsoft.Maui.Controls.Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage(navigation));
    }
}
