using Microsoft.OpenApi.Models;
using FinBeat.Notify.Domain;
using Scalar.AspNetCore;

namespace FinBeat.Notify.Presentation.Api.DependencyInjections;

using Utilities;

internal static class ConfigureApIReferenceExtensions
{
    public static IServiceCollection ConfigureApiVersioningAndApiReference(this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddApiVersioning(o => { o.ReportApiVersions = true; }).AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.IncludeXmlComments(PresentationLayer.Assembly);
            options.IncludeXmlComments(DomainLayer.Assembly);
            
            options.CustomSchemaIds(SwaggerCustomSchema.GetTypeNameWithoutSuffixes);
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "FinBeat Notify API",
                Version = "v1",
                Description = "FinBeat Notify API provides endpoints for managing notification templates and sending notifications.",
                Contact = new OpenApiContact
                {
                    Email = "Stanislav.Zhukov@finbeat.tech",
                    Name = "Stanislav Zhukov"
                }
            });

            options.UseOneOfForPolymorphism();
            options.UseAllOfForInheritance();
            options.SupportNonNullableReferenceTypes();
            options.AddScalarFilters();
        });

        // Enable the following block on .NET 10 release, as XmlDoc in Microsoft.AspNet.OpenApi will be available then
        /*services.AddOpenApi(options =>
        {
            var keycloakOptions = configuration.GetKeycloakOptions<KeycloakAuthenticationOptions>()!;

            var schemeOidc = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OpenIdConnect,
                OpenIdConnectUrl = new Uri(keycloakOptions.OpenIdConnectUrl!),
                Description = "OpenID Connect",
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "OIDC"
                }
            };

            var oauthFlow = new OpenApiOAuthFlow
            {
                TokenUrl = new Uri(keycloakOptions.KeycloakTokenEndpoint),
                AuthorizationUrl = new Uri($"{keycloakOptions.KeycloakUrlRealm}protocol/openid-connect/auth"),
                Scopes = new Dictionary<string, string>
                {
                    { "email", "email" },
                    { "profile", "profile" }
                }
            };

            var schemeOauth = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Description = "OAuth Flow",
                Flows = new OpenApiOAuthFlows
                {
                    Implicit = oauthFlow,
                    ClientCredentials = oauthFlow,
                    AuthorizationCode = oauthFlow,
                    Password = oauthFlow
                },
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "OAuth"
                }
            };
            options.AddDocumentTransformer((document, context, ct) =>
            {
                document.Components ??= new();
                document.Components.SecuritySchemes.Add("OAuth", schemeOauth);
                document.Components.SecuritySchemes.Add("OIDC", schemeOidc);
                return Task.CompletedTask;
            });

            options.AddOperationTransformer((operation, context, ct) =>
            {
                if (!context.Description.ActionDescriptor.EndpointMetadata.OfType<IAuthorizeData>().Any())
                    return Task.CompletedTask;
                operation.Security = new List<OpenApiSecurityRequirement>
                {
                    new()
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Id = "OAuth",
                                    Type = ReferenceType.SecurityScheme
                                }
                            },
                            ["email", "profile"]
                        }
                    }
                };
                return Task.CompletedTask;
            });
        });*/

        return services;
    }
}
