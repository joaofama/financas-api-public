using Base.CrossCutting.Shared.Logging;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Base.Infrastructure.Logging.SqlServer;

public sealed class SqlServerTechnicalErrorLogger
    : ITechnicalErrorLogger
{
    private readonly string _connectionString;

    public SqlServerTechnicalErrorLogger(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("dbFinancasApi")!;
    }

    public async Task LogAsync(TechnicalErrorContext ctx)
    {
        const string sql = """
            INSERT INTO tb_technical_errors
            (
                application,
                environment,
                exception_type,
                exception_message,
                full_exception,
                trace_id,
                path,
                http_method,
                level,
                occurred_at
            )
            VALUES
            (
                @Application,
                @Environment,
                @ExceptionType,
                @ExceptionMessage,
                @FullException,
                @TraceId,
                @Path,
                @HttpMethod,
                @Level,
                @OccurredAt
            );
        """;

        using var conn = new SqlConnection(_connectionString);

        await conn.ExecuteAsync(sql, ctx);
    }
}
