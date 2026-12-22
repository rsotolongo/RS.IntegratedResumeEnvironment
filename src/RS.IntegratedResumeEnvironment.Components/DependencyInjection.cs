using Microsoft.Extensions.DependencyInjection;
using RS.IntegratedResumeEnvironment.Application;
using RS.IntegratedResumeEnvironment.Components.Platform;
using RS.IntegratedResumeEnvironment.Components.State;

namespace RS.IntegratedResumeEnvironment.Components;

/// <summary>
/// Registration of the screens and their state.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the use cases and the screen state.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddComponents(this IServiceCollection services)
    {
        services.AddApplication();
        services.AddSingleton<BackNavigation>();
        services.AddScoped<TerminalState>();
        services.AddScoped<WorkspaceState>();
        return services;
    }
}
