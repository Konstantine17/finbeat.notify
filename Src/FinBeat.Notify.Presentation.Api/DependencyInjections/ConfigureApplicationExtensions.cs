namespace FinBeat.Notify.Presentation.Api.DependencyInjections;

public static class ConfigureApplicationExtensions
{
    public static IApplicationBuilder ConfigureApplication(this IApplicationBuilder app, IHostEnvironment environment, IConfiguration configuration)
    {
        app.UseExceptionHandler();

        if (environment.IsDevelopment())
        {
            
        }
        
        app.UseCors(options =>
        {
            options
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });

        app.UseSwagger(options =>
        {
            options.RouteTemplate = "openapi/{documentName}.json";
        });

        app.UseSwaggerUI(options =>
        {
            options.RoutePrefix = "openapi";
            options.SwaggerEndpoint("/openapi/v1.json", "FinBeat Notify API v1");

            //var keycloakOptions = configuration.GetKeycloakOptions<KeycloakAuthenticationOptions>();

            /*if (!string.IsNullOrWhiteSpace(keycloakOptions?.Audience))
            {
                options.OAuthClientId(keycloakOptions!.Audience);

                if (!string.IsNullOrWhiteSpace(keycloakOptions.Credentials?.Secret))
                {
                    options.OAuthClientSecret(keycloakOptions.Credentials.Secret);
                }

                options.OAuthAppName("FinBeat Notify API");
                options.OAuthScopes("profile", "email");
                options.OAuthUsePkce();
            }*/
        });

        return app;
    }
}
