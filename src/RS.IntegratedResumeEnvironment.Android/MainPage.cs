using Microsoft.AspNetCore.Components.WebView.Maui;
using RS.IntegratedResumeEnvironment.Components.Platform;

namespace RS.IntegratedResumeEnvironment.Android;

internal sealed class MainPage : ContentPage
{
    private readonly BackNavigation _navigation;

    public MainPage(BackNavigation navigation)
    {
        _navigation = navigation;
        BackgroundColor = Color.FromArgb("#0000AA");

        // Android 15 draws edge to edge: keep the content clear of the system bars and the keyboard.
        SafeAreaEdges = SafeAreaEdges.All;
        BlazorWebView view = new() { HostPage = "wwwroot/index.html" };
        view.RootComponents.Add(new RootComponent { Selector = "#app", ComponentType = typeof(Startup) });
        Content = view;
    }

    protected override bool OnBackButtonPressed()
    {
        return _navigation.TryGoBack() || base.OnBackButtonPressed();
    }
}
