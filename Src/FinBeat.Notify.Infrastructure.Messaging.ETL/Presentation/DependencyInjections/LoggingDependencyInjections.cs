using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Utilities.Diagnostics;

namespace FinBeat.Notify.Infrastructure.Messaging.ETL.Presentation.DependencyInjections;

public static class LoggingDependencyInjections
{
    public static IHostApplicationBuilder ConfigureLoggingAndTracing(
        this IHostApplicationBuilder builder, string serviceName
    )
    {
        builder.Services.AddActivitySourceFactory();
        var useOtlpExporter = !string.IsNullOrWhiteSpace(builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]);
        if (!useOtlpExporter) return builder;

        builder.Logging.ClearProviders();

        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
            logging.ParseStateValues = true;
            logging.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService(serviceName));
        });

        builder
            .Services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(serviceName))
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddProcessInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddMeter(PresentationLayer.Name)
                    ;
            })
            .WithTracing(tracing =>
            {
                if (builder.Environment.IsDevelopment())
                    tracing.SetSampler(new AlwaysOnSampler());

                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddSource("Wolverine")
                    .AddSource(PresentationLayer.Name)
                    ;
            });

        builder.AddOpenTelemetryExporters();

        return builder;
    }
    
    private static IHostApplicationBuilder AddOpenTelemetryExporters(
        this IHostApplicationBuilder builder
    )
    {
        builder.Services.ConfigureOpenTelemetryLoggerProvider(logging =>
        {
            logging.AddOtlpExporter();
        });

        builder.Services.ConfigureOpenTelemetryMeterProvider(metrics =>
            metrics.AddOtlpExporter()
        );

        builder.Services.ConfigureOpenTelemetryTracerProvider(tracing =>
            tracing.AddOtlpExporter()
        );

        return builder;
    }
}
