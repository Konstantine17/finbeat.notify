using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace FinBeat.Notify.Presentation.Api.DependencyInjections;

public static class PresentationLayerDependencyInjections
{
    public static IServiceCollection AddPresentationLayerDependencyInjections(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddProblemDetails();

        services.ConfigureApiVersioningAndApiReference(configuration);

        services.ConfigureHttpJsonOptions(options =>
        {
            //options.SerializerOptions.TypeInfoResolverChain.Insert(0, Endpoints.Messaging.Email.EmailMessageDtoContext.Default);
        });

        services.AddCors();

        services.AddDefaultHealthChecks();
        services.AddValidatorsFromAssembly(PresentationLayer.Assembly);
        return services;
    }

    public static IServiceCollection AddDefaultHealthChecks(
        this IServiceCollection services
    )
    {
        services.AddHealthChecks()
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

        return services;
    }
}
