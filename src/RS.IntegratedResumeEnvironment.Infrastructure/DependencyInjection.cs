using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using RS.IntegratedResumeEnvironment.Domain.Sources;
using RS.IntegratedResumeEnvironment.Infrastructure.Local;
using RS.IntegratedResumeEnvironment.Infrastructure.Options;
using RS.IntegratedResumeEnvironment.Infrastructure.Sources;

namespace RS.IntegratedResumeEnvironment.Infrastructure;

/// <summary>
/// Registration of the infrastructure services.
/// </summary>
public static class DependencyInjection
{
    /// <summary>
    /// Registers the live-then-local data sources.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);
        services.AddOptions<ApiOptions>().Bind(configuration.GetSection(ApiOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();
        services.AddOptions<DataOptions>().Bind(configuration.GetSection(DataOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();
        services.AddSingleton<LocalDataReader>();
        services.AddSingleton<LiveThenLocalLoader>();
        services.AddSingleton<ICommandScriptSource, LocalCommandScriptSource>();
        services.AddHttpClient<IApplicationCatalog, ApplicationCatalog>(static (provider, client) => client.BaseAddress = provider.GetRequiredService<IOptions<ApiOptions>>().Value.ContentBaseAddress)
            .AddStandardResilienceHandler(ConfigureResilience);
        services.AddHttpClient<IProfileSource, ProfileSource>(static (provider, client) => client.BaseAddress = provider.GetRequiredService<IOptions<ApiOptions>>().Value.ProfileBaseAddress)
            .AddStandardResilienceHandler(ConfigureResilience);
        services.AddHttpClient<IRepositorySource, RepositorySource>(static (provider, client) => client.BaseAddress = provider.GetRequiredService<IOptions<ApiOptions>>().Value.RepositoriesBaseAddress)
            .AddStandardResilienceHandler(ConfigureResilience);
        return services;
    }

    private static void ConfigureResilience(HttpStandardResilienceOptions options)
    {
        options.TotalRequestTimeout.Timeout = TimeSpan.FromSeconds(5);
        options.AttemptTimeout.Timeout = TimeSpan.FromSeconds(4);
        options.Retry.MaxRetryAttempts = 1;
        options.Retry.Delay = TimeSpan.FromMilliseconds(200);
    }
}
