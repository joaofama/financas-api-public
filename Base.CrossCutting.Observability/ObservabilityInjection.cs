using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace Base.CrossCutting.Observability;

public static class ObservabilityInjection
{
    public static IServiceCollection AddObservability(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var options = new ObservabilityOptions
        {
            EnableOpenTelemetry = configuration.GetValue<bool>("ENABLE_OPENTELEMETRY"),
            EnableJaeger = configuration.GetValue<bool>("ENABLE_JAEGER"),
            EnableGrafana = configuration.GetValue<bool>("ENABLE_GRAFANA")
        };

        if (!options.EnableOpenTelemetry)
            return services;

        services.AddOpenTelemetry()
            .ConfigureResource(r =>
                r.AddService("Financas.Api"))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddEntityFrameworkCoreInstrumentation();                    

                if (options.EnableJaeger)
                    tracing.AddJaegerExporter();
            })
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation();

                if (options.EnableGrafana)
                    metrics.AddPrometheusExporter();
            });

        return services;
    }
}
