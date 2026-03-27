using Scalar.AspNetCore;

namespace FinBeat.Notify.Presentation.Api.Endpoints;

public static class ApiReferenceEndpoint
{
    public static IEndpointRouteBuilder MapApiReference(
        this IEndpointRouteBuilder builder,
        IConfiguration configuration,
        IHostEnvironment environment
    )
    {
        //if (!environment.IsDevelopment()) return builder;
#if !WOLVERINE_CODEGEN

        //var keycloakOptions = configuration.GetKeycloakOptions<KeycloakAuthenticationOptions>()!;
        // Enable the following block on .NET 10 release, as XmlDoc in Microsoft.AspNet.OpenApi will be available then
        //builder.MapOpenApi();
        builder.MapScalarApiReference(options =>
        {
            options
                .WithTheme(ScalarTheme.DeepSpace)
                .WithLayout(ScalarLayout.Modern)
                .WithTitle("FinBeat Notify API")
                .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
                ;

            /*options.AddPreferredSecuritySchemes("OAuth" *//*, "OIDC"*//*);

            options.AddOAuth2Authentication("OAuth", scheme =>
            {
                scheme.Flows = new ScalarFlows
                {
                    AuthorizationCode = new AuthorizationCodeFlow
                    {
                        ClientId = keycloakOptions.Audience
                    },
                    ClientCredentials = new ClientCredentialsFlow
                    {
                        ClientId = keycloakOptions.Audience,
                        ClientSecret = keycloakOptions.Credentials.Secret
                    },
                    Implicit = new ImplicitFlow
                    {
                        ClientId = keycloakOptions.Audience
                    },
                    Password = new PasswordFlow
                    {
                        ClientId = keycloakOptions.Audience,
                    }
                };
                scheme.DefaultScopes = ["profile", "email"];
            });*/
        });

#endif
        return builder;
    }
}
