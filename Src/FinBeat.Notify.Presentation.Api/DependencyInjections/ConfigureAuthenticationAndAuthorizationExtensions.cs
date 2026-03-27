namespace FinBeat.Notify.Presentation.Api.DependencyInjections;

internal static class ConfigureAuthenticationAndAuthorizationExtensions
{
    /*public static IServiceCollection ConfigureAuthenticationAndAuthorization(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.AddKeycloakWebApiAuthentication(
            configuration,
            options =>
            {
                options.Audience = configuration["Keycloak:Audience"];
                options.RequireHttpsMetadata = false;
            }
        );

        services.AddAuthorization(o =>
        {
            o.AddPolicy(Policies.NotifyServiceTemplates,
                b =>
                {
                    b.RequireRealmRoles(Policies.NotifyServiceTemplates);
                });
        }).AddKeycloakAuthorization(configuration).AddAuthorizationServer(configuration);
        services.AddAuthorizationBuilder();

        return services;
    }*/
}
