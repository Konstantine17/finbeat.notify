using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace FinBeat.Notify.Infrastructure.DependencyInjection;

using Domain.Services;
using Services;

public static class InfrastructureLayerConfigurations
{
    public static IServiceCollection ConfigureInfrastructureLayerServices(this IServiceCollection services,
        IConfiguration configuration, Assembly? assembly = null)
    {
        services.AddIntermediateServices();
        services.AddHttpClient();
        services.AddMessaging(configuration, assembly);
        services.TryAddScoped<IWebhookService, WebhookService>();
        return services;
    }

    private static IServiceCollection AddIntermediateServices(this IServiceCollection services)
    {
        services.AddMediator(static options =>
        {
            options.Assemblies = [typeof(InfrastructureLayerConfigurations)];
            options.ServiceLifetime = ServiceLifetime.Scoped;
        });
        return services;
    }
}
