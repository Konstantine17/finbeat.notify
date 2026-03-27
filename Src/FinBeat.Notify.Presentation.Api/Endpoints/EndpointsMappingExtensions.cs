using Asp.Versioning;
using Asp.Versioning.Builder;
using FinBeat.Notify.Presentation.Api.Endpoints.History;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace FinBeat.Notify.Presentation.Api.Endpoints;

using Messaging;
using WebHook;
using Templates;

public static class EndpointsMappingExtensions
{
    public static IEndpointRouteBuilder MapEndpoints(
        this IEndpointRouteBuilder builder,
        IConfiguration configuration,
        IHostEnvironment environment
        )
    {
        builder.MapApiReference(configuration, environment);

        builder.MapHealthChecks("/health");
        builder.MapHealthChecks(
            "/alive",
            new HealthCheckOptions { Predicate = r => r.Tags.Contains("live") }
        );

        builder.MapVersionedEndpoints();

        return builder;
    }

    internal static IVersionedEndpointRouteBuilder MapVersionedEndpoints(this IEndpointRouteBuilder builder)
    {
        var versionedApi = builder
            .NewVersionedApi()
            .HasApiVersion(new ApiVersion(1))
            .ReportApiVersions();
        var group = versionedApi.MapGroup("v{version:apiVersion}");
        
        group.MapMessagingEndpoints();
        group.MapTemplateEndpoints();
        group.MapCallbackEndpoints();
        group.MapHistoryEndpoints();
        
        return versionedApi;
    }
}
