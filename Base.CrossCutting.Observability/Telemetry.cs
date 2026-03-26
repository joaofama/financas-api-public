using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Base.CrossCutting.Observability;

public static class Telemetry
{
    public const string ServiceName = "Financas.Api";

    public static readonly ActivitySource ActivitySource =
        new(ServiceName);

    public static Activity? StartRepositoryActivity(
        string? sql = null,
        [CallerMemberName] string memberName = "",
        [CallerFilePath] string filePath = "")
    {
        var className = Path.GetFileNameWithoutExtension(filePath);

        var activity = ActivitySource.StartActivity(
            $"{className}.{memberName}",
            ActivityKind.Internal);

        if (activity is null)
            return null;

        activity.SetTag("db.system", "mssql");
        activity.SetTag("db.operation", "SELECT");

        // 🔐 SQL SOMENTE SE HABILITADO
        if (!string.IsNullOrWhiteSpace(sql) && TelemetryOptions.IncludeSql)
        {
            activity.SetTag("db.statement", sql);
        }

        return activity;
    }
}
