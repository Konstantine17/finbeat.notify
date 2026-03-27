using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FinBeat.Notify.Application.DependencyInjection;

using Domain;

public static class ApplicationLayerConfigurations
{
    public static IServiceCollection ConfigureApplicationLayerServices(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddIntermediateServices();
        services.TryAddSingleton(TimeProvider.System);
        return services;
    }
    
    private static IServiceCollection AddIntermediateServices(this IServiceCollection services)
    {
        services.AddMediator(static options =>
        {
            options.Assemblies = [typeof(ApplicationLayer), typeof(DomainLayer)];
            options.ServiceLifetime = ServiceLifetime.Scoped;
        });
        return services;
    }
}
