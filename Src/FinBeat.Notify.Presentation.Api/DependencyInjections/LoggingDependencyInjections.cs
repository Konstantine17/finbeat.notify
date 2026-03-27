using LMS.Platform.Common.Libraries.Observability;

namespace FinBeat.Notify.Presentation.Api.DependencyInjections;

public static class LoggingDependencyInjections
{
    public static IHostApplicationBuilder ConfigureLoggingAndTracing(
        this IHostApplicationBuilder builder, string serviceName
    )
    {
        builder.Services.AddActivitySourceFactory();
        builder.Services.AddObservabilityFromConfiguration(builder.Configuration);

        return builder;
    }
}
