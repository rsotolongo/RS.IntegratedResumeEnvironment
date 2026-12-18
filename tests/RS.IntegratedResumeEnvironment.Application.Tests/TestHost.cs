using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Domain.Sources;

namespace RS.IntegratedResumeEnvironment.Application.Tests;

internal static class TestHost
{
    public static ServiceProvider Build(Action<IServiceCollection>? configure = null)
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddApplication();
        services.AddSingleton(Substitute.For<IApplicationCatalog>());
        services.AddSingleton(Substitute.For<ICommandScriptSource>());
        services.AddSingleton(Substitute.For<IProfileSource>());
        services.AddSingleton(Substitute.For<IRepositorySource>());
        configure?.Invoke(services);
        return services.BuildServiceProvider(validateScopes: true);
    }

    public static ISender SenderOf(AsyncServiceScope scope)
    {
        return scope.ServiceProvider.GetRequiredService<ISender>();
    }
}
