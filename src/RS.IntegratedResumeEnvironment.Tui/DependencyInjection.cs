using Microsoft.Extensions.DependencyInjection;
using RS.IntegratedResumeEnvironment.Application;

namespace RS.IntegratedResumeEnvironment.Tui;

/// <summary>
/// Registration of what the terminal screens need.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases and the background work of the screens.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddTui(this IServiceCollection services)
    {
        services.AddApplication();
        services.AddSingleton<BackgroundWork>();
        return services;
    }
}
