DROP TABLE IF EXISTS dbo.tb_technical_errors;
GO

CREATE TABLE dbo.tb_technical_errors (
    error_id BIGINT IDENTITY PRIMARY KEY,
    application NVARCHAR(100) NOT NULL,
    environment NVARCHAR(50) NOT NULL,

    exception_type NVARCHAR(200) NOT NULL,
    exception_message NVARCHAR(MAX) NOT NULL,
    full_exception NVARCHAR(MAX) NOT NULL,

    trace_id NVARCHAR(100) NULL,
    path NVARCHAR(500) NULL,
    http_method NVARCHAR(10) NULL,
    level INT NOT NULL,

    occurred_at DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);

CREATE INDEX IX_tb_technical_errors_occurred_at
    ON dbo.tb_technical_errors (occurred_at DESC);

CREATE INDEX IX_tb_technical_errors_trace_id
    ON dbo.tb_technical_errors (trace_id);
GO



