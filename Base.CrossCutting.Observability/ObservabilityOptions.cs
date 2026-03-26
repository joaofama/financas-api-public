namespace Base.CrossCutting.Observability;

public sealed class ObservabilityOptions
{
    public bool EnableOpenTelemetry { get; init; }
    public bool EnableJaeger { get; init; }
    public bool EnableGrafana { get; init; }
}
