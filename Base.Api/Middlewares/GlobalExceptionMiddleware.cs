using Base.CrossCutting.Shared.Errors;
using Base.CrossCutting.Shared.Extensions;
using Base.CrossCutting.Shared.Logging;
using Base.Domain.Exceptions;
using FluentValidation;
using System.Diagnostics;
using System.Text.Json;

namespace Base.Api.Middlewares;

public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IServiceScopeFactory _scopeFactory;

    public GlobalExceptionMiddleware(
RequestDelegate next,
    ILogger<GlobalExceptionMiddleware> logger,
    IServiceScopeFactory scopeFactory)
    {
        _next = next;
        _logger = logger;
        _scopeFactory = scopeFactory;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await HandleValidation(context, ex);
        }
        catch (DomainException ex)
        {
            await HandleDomain(context, ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            await HandleUnauthorized(context, ex);
        }
        catch (Exception ex)
        {
            await HandleUnexpected(context, ex);
        }
    }

    private async Task HandleValidation(
        HttpContext context,
        ValidationException ex)
    {
        var response = new ErrorResponse
        {
            Status = StatusCodes.Status422UnprocessableEntity,
            Message = "Erro de validação.",
            Errors = ex.Errors.Select(e => new ErrorDetail
            {
                Field = e.PropertyName,
                Message = e.ErrorMessage
            }),
            TraceId = context.TraceIdentifier
        };

        context.Response.StatusCode = response.Status;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }

    private async Task HandleDomain(
        HttpContext context,
        DomainException ex)
    {
        var response = new ErrorResponse
        {
            Status = StatusCodes.Status400BadRequest,
            Message = "Erro de regra de negócio.",
            Errors = new[]
            {
            new ErrorDetail
            {
                Field = "",
                Message = ex.Message
            }
        },
            TraceId = context.TraceIdentifier
        };

        context.Response.StatusCode = response.Status;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }


    private async Task HandleUnauthorized(
        HttpContext context,
        Exception ex)
    {
        _logger.LogWarning(
            ex,
            "Unauthorized request {Method} {Path} | TraceId: {TraceId}",
            context.Request.Method,
            context.Request.Path,
            context.TraceIdentifier);

        var response = new ErrorResponse
        {
            Status = StatusCodes.Status401Unauthorized,
            Message = "Não autorizado.",
            TraceId = context.TraceIdentifier
        };

        context.Response.StatusCode = response.Status;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }

    private async Task HandleUnexpected(
        HttpContext context,
        Exception ex)
    {
        // ======================================================
        // 1) LOG OPERACIONAL (Console / OpenTelemetry / etc.)
        // ======================================================
        _logger.LogError(
            ex,
            "Error processing request {Method} {Path} | TraceId: {TraceId}",
            context.Request.Method,
            context.Request.Path,
            context.TraceIdentifier);

        // ======================================================
        // 2) LOG TÉCNICO PERSISTENTE (SQL Server)
        // ======================================================
        try
        {
            using var scope = _scopeFactory.CreateScope();

            var technicalLogger =
                scope.ServiceProvider.GetRequiredService<ITechnicalErrorLogger>();

            var rootException = ex.GetRootException();

            await technicalLogger.LogAsync(new TechnicalErrorContext
            {
                Application = "Financas.Api",

                Environment = scope.ServiceProvider
                    .GetRequiredService<IHostEnvironment>()
                    .EnvironmentName,

                // 🔹 Resumo (InnerException final)
                ExceptionType = rootException.GetType().Name,
                
                ExceptionMessage = rootException.Message.Truncate(4000),

                FullException = ex.ToString().Truncate(8000),

                TraceId = Activity.Current?.TraceId.ToString()
                          ?? context.TraceIdentifier,

                Path = context.Request.Path,
                HttpMethod = context.Request.Method,

                Level = TechnicalErrorLevel.Error
            });
        }
        catch (Exception logEx)
        {
            // 🚨 Logger nunca pode derrubar a API
            _logger.LogError(
                logEx,
                "Failed to persist technical error log | TraceId: {TraceId}",
                context.TraceIdentifier);
        }

        // ======================================================
        // 3) RESPOSTA PADRÃO AO CLIENTE
        // ======================================================
        var response = new ErrorResponse
        {
            Status = StatusCodes.Status500InternalServerError,
            Message = "Ocorreu um erro inesperado. Tente novamente mais tarde.",
            TraceId = context.TraceIdentifier
        };

        context.Response.StatusCode = response.Status;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }

}
