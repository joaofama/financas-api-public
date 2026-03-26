namespace Base.CrossCutting.Observability;

public static class TelemetryOptions
{
    public static bool IncludeSql =>
        Environment.GetEnvironmentVariable("OTEL_INCLUDE_SQL") == "true";
}
