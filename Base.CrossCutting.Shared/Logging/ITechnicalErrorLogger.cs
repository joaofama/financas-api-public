namespace Base.CrossCutting.Shared.Logging;

/// <summary>
/// Contrato para registro de erros técnicos.
/// Implementação deve estar na Infrastructure.
/// </summary>
public interface ITechnicalErrorLogger
{
    Task LogAsync(TechnicalErrorContext context);
}
