using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProQualEx.TextUtils;
using RS.IntegratedResumeEnvironment.Application.Abstractions.Messaging;
using RS.IntegratedResumeEnvironment.Application.Behaviors;

namespace RS.IntegratedResumeEnvironment.Application;

internal static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddTextUtils();
        services.AddScoped<ISender, Sender>();
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddValidatorsFromAssembly(typeof(IApplicationMarker).Assembly, includeInternalTypes: true);
        return services.AddHandlers(typeof(IApplicationMarker).Assembly);
    }

    private static IServiceCollection AddHandlers(this IServiceCollection services, System.Reflection.Assembly assembly)
    {
        foreach (Type type in assembly.GetTypes().Where(static candidate => candidate is { IsClass: true, IsAbstract: false }))
        {
            foreach (Type contract in type.GetInterfaces().Where(IsHandlerContract))
            {
                services.AddScoped(contract, type);
            }
        }

        return services;
    }

    private static bool IsHandlerContract(Type contract)
    {
        return contract.IsGenericType
            && (contract.GetGenericTypeDefinition() == typeof(ICommandHandler<,>) || contract.GetGenericTypeDefinition() == typeof(IQueryHandler<,>));
    }
}
