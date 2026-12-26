using System.Runtime.CompilerServices;
using Terminal.Gui.App;
using Terminal.Gui.Drivers;

namespace RS.IntegratedResumeEnvironment.Tui.Hosting;

// Terminal.Gui 2.6.0 takes a component factory only through a constructor that is not public. This is the one
// place that uses it, and HostedTerminalTests fail if an upgrade takes it away.
internal static class HostedApplication
{
    public static IApplication Create(IComponentFactory<char> factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return NewApplication(factory) is IApplication application
            ? application
            : throw new InvalidOperationException("Terminal.Gui did not return an application.");
    }

    [UnsafeAccessor(UnsafeAccessorKind.Constructor)]
    [return: UnsafeAccessorType("Terminal.Gui.App.ApplicationImpl, Terminal.Gui")]
    private static extern object NewApplication(IComponentFactory factory);
}
